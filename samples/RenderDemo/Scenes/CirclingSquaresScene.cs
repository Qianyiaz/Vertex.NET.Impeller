using System.Diagnostics;
using Vertex.NET.Impeller;

namespace RenderDemo.Scenes;

public sealed class CirclingSquaresScene : IScene
{
    private readonly Stopwatch _st = Stopwatch.StartNew();

    public void Render(ImpellerDisplayListBuilder builder, SceneParameters parameters)
    {
        using var paint = Impeller.PaintNew();
        paint.SetColor(ImpellerColors.Red);

        var minDim = MathF.Min(parameters.Width, parameters.Height);
        var centerX = parameters.Width * 0.5f;
        var centerY = parameters.Height * 0.5f;
        var orbitRadius = minDim * 0.3f;
        var squareSize = minDim * 0.12f;

        var rect = new ImpellerRect
        {
            X = -squareSize * 0.5f,
            Y = -squareSize * 0.5f,
            Width = squareSize,
            Height = squareSize
        };

        var t = (float)_st.Elapsed.TotalSeconds;
        const int count = 5;

        for (var i = 0; i < count; i++)
        {
            var angle = t * MathF.PI / 3f + i * MathF.Tau / count;
            builder.Save();
            builder.Translate(
                centerX + orbitRadius * MathF.Cos(angle),
                centerY + orbitRadius * MathF.Sin(angle));
            builder.Rotate(t * 90f + i * 20f);
            builder.DrawRect(rect, paint);
            builder.Restore();
        }
    }
}
