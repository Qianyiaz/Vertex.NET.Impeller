using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Generator.Patching;

internal class AutoDisposablePatch(string prefix) : MyPostPatch
{
    protected override bool ShouldProcess(string file) => file.Contains("Handles");

    protected override CompilationUnitSyntax ProcessRoot(CompilationUnitSyntax root)
    {
        root = EnsureUsings(root);
        var rewriter = new AutoDisposableRewriter(prefix);
        return rewriter.Visit(root) as CompilationUnitSyntax ?? root;
    }

    private static CompilationUnitSyntax EnsureUsings(CompilationUnitSyntax root)
    {
        var hasRcs = root.Usings.Any(u => u.Name?.ToString() == "System.Runtime.CompilerServices");
        if (hasRcs) return root;
        return root.AddUsings(SyntaxFactory.UsingDirective(SyntaxFactory.ParseName("System.Runtime.CompilerServices"))
            .WithTrailingTrivia(SyntaxFactory.CarriageReturnLineFeed));
    }

    private class AutoDisposableRewriter(string prefix) : CSharpSyntaxRewriter
    {
        public override SyntaxNode VisitStructDeclaration(StructDeclarationSyntax node)
        {
            if (node.BaseList?.Types.Any(t => t.ToString() == "IDisposable") == true)
                return node;

            var handleProperty = node.Members
                .OfType<PropertyDeclarationSyntax>()
                .FirstOrDefault(p => p.Identifier.Text == "Handle");

            if (handleProperty == null)
                return node;

            var isReadonlyStruct = node.Modifiers.Any(SyntaxKind.ReadOnlyKeyword);
            var hasSetter = handleProperty.AccessorList?.Accessors
                .Any(a => a.IsKind(SyntaxKind.SetAccessorDeclaration)) == true;

            if (!hasSetter)
            {
                var accessors = handleProperty.AccessorList!.Accessors;
                var initAccessor = accessors.FirstOrDefault(a => a.IsKind(SyntaxKind.InitAccessorDeclaration));

                var setAccessor = SyntaxFactory.AccessorDeclaration(SyntaxKind.SetAccessorDeclaration)
                    .AddModifiers(SyntaxFactory.Token(SyntaxKind.PrivateKeyword))
                    .WithSemicolonToken(SyntaxFactory.Token(SyntaxKind.SemicolonToken));

                var newAccessors = initAccessor != null
                    ? accessors.Replace(initAccessor, setAccessor)
                    : accessors.Add(setAccessor);

                var newHandle = handleProperty.WithAccessorList(
                    handleProperty.AccessorList!.WithAccessors(newAccessors));

                node = node.WithMembers(node.Members.Replace(handleProperty, newHandle));
            }

            if (isReadonlyStruct)
            {
                node = node.WithModifiers(node.Modifiers.Remove(
                    node.Modifiers.First(m => m.IsKind(SyntaxKind.ReadOnlyKeyword))));
            }

            var shortName = node.Identifier.Text.StartsWith(prefix)
                ? node.Identifier.Text[prefix.Length..]
                : node.Identifier.Text;

            var releaseCall = SyntaxFactory.InvocationExpression(
                SyntaxFactory.MemberAccessExpression(
                    SyntaxKind.SimpleMemberAccessExpression,
                    SyntaxFactory.IdentifierName(prefix),
                    SyntaxFactory.IdentifierName($"{shortName}ReleaseNative")),
                SyntaxFactory.ArgumentList(
                    SyntaxFactory.SingletonSeparatedList(SyntaxFactory.Argument(SyntaxFactory.ThisExpression()))));

            var methodImplAttribute = SyntaxFactory.AttributeList(
                SyntaxFactory.SingletonSeparatedList(
                    SyntaxFactory.Attribute(
                        SyntaxFactory.ParseName("MethodImpl"),
                        SyntaxFactory.AttributeArgumentList(
                            SyntaxFactory.SingletonSeparatedList(
                                SyntaxFactory.AttributeArgument(
                                    SyntaxFactory.MemberAccessExpression(
                                        SyntaxKind.SimpleMemberAccessExpression,
                                        SyntaxFactory.IdentifierName("MethodImplOptions"),
                                        SyntaxFactory.IdentifierName("AggressiveInlining"))))))));

            var statements = new List<StatementSyntax>
            {
                SyntaxFactory.ExpressionStatement(releaseCall),
                SyntaxFactory.ExpressionStatement(
                    SyntaxFactory.AssignmentExpression(
                        SyntaxKind.SimpleAssignmentExpression,
                        SyntaxFactory.IdentifierName("Handle"),
                        SyntaxFactory.LiteralExpression(SyntaxKind.DefaultLiteralExpression)))
            };

            var disposeMethod = SyntaxFactory.MethodDeclaration(
                    SyntaxFactory.PredefinedType(SyntaxFactory.Token(SyntaxKind.VoidKeyword)), "Dispose")
                .AddModifiers(SyntaxFactory.Token(SyntaxKind.PublicKeyword))
                .AddAttributeLists(methodImplAttribute)
                .WithBody(SyntaxFactory.Block(statements))
                .WithLeadingTrivia(
                    SyntaxFactory.Comment("/// <inheritdoc/>"),
                    SyntaxFactory.CarriageReturnLineFeed);

            var baseList = node.BaseList ?? SyntaxFactory.BaseList();
            baseList = baseList.AddTypes(SyntaxFactory.SimpleBaseType(SyntaxFactory.ParseTypeName("IDisposable")));

            return node.WithBaseList(baseList).AddMembers(disposeMethod);
        }
    }
}