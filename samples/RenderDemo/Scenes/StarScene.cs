using System.Diagnostics;
using Vertex.NET.Impeller;

namespace RenderDemo.Scenes;

public sealed class StarScene : IScene
{
    private readonly Stopwatch _st = Stopwatch.StartNew();

    public void Render(ImpellerDisplayListBuilder builder, SceneParameters parameters)
    {
        const int points = 5;
        var outerR = MathF.Min(parameters.Width, parameters.Height) * 0.35f;
        var innerR = outerR * 0.4f;

        using var path = Impeller.PathBuilderNew();
        for (var i = 0; i < points * 2; i++)
        {
            var r = (i & 1) == 0 ? outerR : innerR;
            var a = i * MathF.PI / points - MathF.PI * 0.5f;
            var p = new ImpellerPoint(r * MathF.Cos(a), r * MathF.Sin(a));
            if (i == 0) path.MoveTo(p);
            else path.LineTo(p);
        }
        path.Close();
        using var star = path.TakePathNew(ImpellerFillType.FillTypeNonZero);

        ReadOnlySpan<ImpellerColor> colors =
        [
            ImpellerColors.DarkOrange,
            ImpellerColors.Yellow,
            ImpellerColors.DeepPink,
        ];
        ReadOnlySpan<float> stops = [0f, 0.5f, 1f];

        using var gradient = Impeller.CreateLinearGradient(
            new ImpellerPoint(-outerR, -outerR),
            new ImpellerPoint(outerR, outerR),
            colors, stops, ImpellerTileMode.TileModeClamp);

        using var paint = Impeller.PaintNew();
        paint.SetColorSource(gradient);

        var t = (float)_st.Elapsed.TotalSeconds;
        builder.Save();
        builder.Translate(parameters.Width * 0.5f, parameters.Height * 0.5f);
        builder.Rotate(t * 0.8f * 180f / MathF.PI);
        builder.DrawPath(star, paint);
        builder.Restore();
    }
}
