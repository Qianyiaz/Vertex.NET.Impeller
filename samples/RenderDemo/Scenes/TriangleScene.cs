using Vertex.NET.Impeller;

namespace RenderDemo.Scenes;

public sealed class TriangleScene : IScene
{
    public void Render(ImpellerDisplayListBuilder builder, SceneParameters parameters)
    {
        var w = parameters.Width;
        var h = parameters.Height;
        var s = MathF.Min(w, h) * 0.17f;
        var cx = w * 0.40f;
        var cy = h * 0.52f;

        using var solid = Impeller.PaintNew();
        using var rainbowPaint = Impeller.PaintNew();

        solid.SetColor(ImpellerColors.Black);
        builder.DrawPaint(solid);

        var top = new ImpellerPoint(cx, cy - s);
        var left = new ImpellerPoint(cx - s * 0.866f, cy + s * 0.5f);
        var right = new ImpellerPoint(cx + s * 0.866f, cy + s * 0.5f);

        var hitLeft = new ImpellerPoint(
            top.X + (left.X - top.X) * 0.70f,
            top.Y + (left.Y - top.Y) * 0.70f);
        var exitTop = new ImpellerPoint(
            top.X + (right.X - top.X) * 0.55f,
            top.Y + (right.Y - top.Y) * 0.55f);
        var exitBottom = new ImpellerPoint(
            top.X + (right.X - top.X) * 0.88f,
            top.Y + (right.Y - top.Y) * 0.88f);
        var exitMid = new ImpellerPoint(
            (exitTop.X + exitBottom.X) * 0.5f,
            (exitTop.Y + exitBottom.Y) * 0.5f);

        var rainbowRight = w * 0.98f;
        var endTop = new ImpellerPoint(rainbowRight, exitTop.Y - s * 0.20f);
        var endBottom = new ImpellerPoint(rainbowRight, exitBottom.Y + s * 0.55f);

        using (var pb = Impeller.PathBuilderNew())
        {
            pb.MoveTo(exitTop);
            pb.LineTo(endTop);
            pb.LineTo(endBottom);
            pb.LineTo(exitBottom);
            pb.Close();
            using var rainbow = pb.TakePathNew(ImpellerFillType.FillTypeNonZero);

            ReadOnlySpan<ImpellerColor> spectrum =
            [
                ImpellerColors.Red,
                ImpellerColors.DarkOrange,
                ImpellerColors.Yellow,
                ImpellerColors.Lime,
                ImpellerColors.DeepSkyBlue,
                ImpellerColors.RoyalBlue,
                ImpellerColors.DarkViolet,
            ];
            ReadOnlySpan<float> stops = [0f, 0.14f, 0.30f, 0.50f, 0.68f, 0.85f, 1f];

            using var gradient = Impeller.CreateLinearGradient(
                new ImpellerPoint(0, exitTop.Y),
                new ImpellerPoint(0, endBottom.Y),
                spectrum, stops, ImpellerTileMode.TileModeClamp);

            rainbowPaint.SetColorSource(gradient);
            builder.DrawPath(rainbow, rainbowPaint);
        }

        using (var pb = Impeller.PathBuilderNew())
        {
            pb.MoveTo(top);
            pb.LineTo(left);
            pb.LineTo(right);
            pb.Close();
            using var prism = pb.TakePathNew(ImpellerFillType.FillTypeNonZero);

            solid.SetColor(ImpellerColors.SkyBlue.WithAlpha(36));
            builder.DrawPath(prism, solid);

            using (var innerPb = Impeller.PathBuilderNew())
            {
                innerPb.MoveTo(hitLeft);
                innerPb.LineTo(exitTop);
                innerPb.LineTo(exitBottom);
                innerPb.Close();
                using var cone = innerPb.TakePathNew(ImpellerFillType.FillTypeNonZero);

                solid.SetColor(ImpellerColors.LightCyan.WithAlpha(46));
                builder.DrawPath(cone, solid);
            }

            solid.SetDrawStyle(ImpellerDrawStyle.DrawStyleStroke);

            using (var rayPb = Impeller.PathBuilderNew())
            {
                rayPb.MoveTo(hitLeft);
                rayPb.LineTo(exitMid);
                using var ray = rayPb.TakePathNew(ImpellerFillType.FillTypeNonZero);

                solid.SetColor(ImpellerColors.White.WithAlpha(217));
                solid.SetStrokeWidth(1.6f);
                builder.DrawPath(ray, solid);
            }

            solid.SetColor(ImpellerColors.LightBlue.WithAlpha(242));
            solid.SetStrokeWidth(2.0f);
            solid.SetStrokeJoin(ImpellerStrokeJoin.StrokeJoinRound);
            builder.DrawPath(prism, solid);
        }

        using (var beamPb = Impeller.PathBuilderNew())
        {
            beamPb.MoveTo(new ImpellerPoint(0, h * 0.66f));
            beamPb.LineTo(hitLeft);
            using var beam = beamPb.TakePathNew(ImpellerFillType.FillTypeNonZero);

            solid.SetColor(ImpellerColors.Gainsboro);
            solid.SetStrokeWidth(1.8f);
            builder.DrawPath(beam, solid);
        }
    }
}
