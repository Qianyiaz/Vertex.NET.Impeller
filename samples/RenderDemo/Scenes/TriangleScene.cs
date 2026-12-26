using Vertex.NET.Impeller;

namespace RenderDemo.Scenes;

public sealed class TriangleScene : IScene
{
    public void Render(ImpellerDisplayListBuilder builder, SceneParameters parameters)
    {
        var w = parameters.Width;
        var h = parameters.Height;
        var m = MathF.Min(w, h);

        var s = m * 0.23f;
        var cx = w * 0.46f;
        var cy = h * 0.44f;

        using var paint = Impeller.PaintNew();
        using var rainbowPaint = Impeller.PaintNew();
        using var prismPaint = Impeller.PaintNew();

        paint.SetColor(ImpellerColor.FromRgb(3, 5, 8));
        builder.DrawPaint(paint);

        var top = new ImpellerPoint(cx, cy - s);
        var left = new ImpellerPoint(cx - s * 0.866f, cy + s * 0.5f);
        var right = new ImpellerPoint(cx + s * 0.866f, cy + s * 0.5f);

        var hitLeftX = top.X + (left.X - top.X) * 0.62f;
        var hitLeftY = top.Y + (left.Y - top.Y) * 0.62f;
        var hitLeft = new ImpellerPoint(hitLeftX, hitLeftY);

        var exitTopX = top.X + (right.X - top.X) * 0.44f;
        var exitTopY = top.Y + (right.Y - top.Y) * 0.44f;
        var exitTop = new ImpellerPoint(exitTopX, exitTopY);

        var exitBottomX = top.X + (right.X - top.X) * 0.68f;
        var exitBottomY = top.Y + (right.Y - top.Y) * 0.68f;
        var exitBottom = new ImpellerPoint(exitBottomX, exitBottomY);

        var exitMidX = (exitTopX + exitBottomX) * 0.5f;
        var exitMidY = (exitTopY + exitBottomY) * 0.5f;
        var exitMid = new ImpellerPoint(exitMidX, exitMidY);

        var farX = w * 1.04f;
        var farTopY = exitTopY + s * 0.26f;
        var farBottomY = exitBottomY + s * 0.26f + s * 0.16f;
        var farTop = new ImpellerPoint(farX, farTopY);
        var farBottom = new ImpellerPoint(farX, farBottomY);

        using var prismPb = Impeller.PathBuilderNew();
        prismPb.MoveTo(top);
        prismPb.LineTo(left);
        prismPb.LineTo(right);
        prismPb.Close();
        using var prismPath = prismPb.TakePathNew(ImpellerFillType.FillTypeNonZero);

        paint.SetDrawStyle(ImpellerDrawStyle.DrawStyleStroke);
        paint.SetStrokeJoin(ImpellerStrokeJoin.StrokeJoinRound);
        paint.SetColor(ImpellerColor.FromRgb(110, 205, 240).WithAlpha(26));
        paint.SetStrokeWidth(s * 0.09f);
        builder.DrawPath(prismPath, paint);

        var prismTopColor = ImpellerColor.FromRgb(6, 15, 24).WithAlpha(240);
        var prismMidColor = ImpellerColor.FromRgb(13, 36, 52).WithAlpha(244);
        var prismBottomColor = ImpellerColor.FromRgb(5, 13, 20).WithAlpha(248);

        using (var glassFill = Impeller.CreateLinearGradient(
                   top,
                   new ImpellerPoint(cx + s * 0.35f, cy + s * 0.65f),
                   [prismTopColor, prismMidColor, prismBottomColor],
                   [0f, 0.55f, 1f],
                   ImpellerTileMode.TileModeClamp))
        {
            prismPaint.SetDrawStyle(ImpellerDrawStyle.DrawStyleFill);
            prismPaint.SetColorSource(glassFill);
            builder.DrawPath(prismPath, prismPaint);
        }

        using (var innerFog = Impeller.CreateLinearGradient(
                   new ImpellerPoint(cx, cy + s * 0.05f),
                   new ImpellerPoint(cx, cy + s * 0.52f),
                   [ImpellerColor.FromRgb(40, 120, 150).WithAlpha(0),
                    ImpellerColor.FromRgb(48, 140, 170).WithAlpha(52)],
                   [0f, 1f],
                   ImpellerTileMode.TileModeClamp))
        {
            prismPaint.SetColorSource(innerFog);
            builder.DrawPath(prismPath, prismPaint);
        }

        using var conePb = Impeller.PathBuilderNew();
        conePb.MoveTo(hitLeft);
        conePb.LineTo(exitTop);
        conePb.LineTo(exitBottom);
        conePb.Close();
        using var conePath = conePb.TakePathNew(ImpellerFillType.FillTypeNonZero);

        using (var coneGrad = Impeller.CreateLinearGradient(
                   hitLeft,
                   exitMid,
                   [ImpellerColors.White.WithAlpha(150),
                    ImpellerColor.FromRgb(150, 230, 255).WithAlpha(85),
                    ImpellerColor.FromRgb(85, 185, 225).WithAlpha(15)],
                   [0f, 0.45f, 1f],
                   ImpellerTileMode.TileModeClamp))
        {
            prismPaint.SetColorSource(coneGrad);
            builder.DrawPath(conePath, prismPaint);
        }

        using (var corePb = Impeller.PathBuilderNew())
        {
            corePb.MoveTo(hitLeft);
            corePb.LineTo(exitMid);
            using var corePath = corePb.TakePathNew(ImpellerFillType.FillTypeNonZero);

            paint.SetDrawStyle(ImpellerDrawStyle.DrawStyleStroke);
            paint.SetStrokeWidth(MathF.Max(1.0f, s * 0.012f));
            paint.SetColor(ImpellerColors.White.WithAlpha(190));
            builder.DrawPath(corePath, paint);
        }

        var beamStart = new ImpellerPoint(-w * 0.02f, hitLeftY + s * 0.52f);
        using (var beamPb = Impeller.PathBuilderNew())
        {
            beamPb.MoveTo(beamStart);
            beamPb.LineTo(hitLeft);
            using var beamPath = beamPb.TakePathNew(ImpellerFillType.FillTypeNonZero);

            paint.SetDrawStyle(ImpellerDrawStyle.DrawStyleStroke);
            paint.SetStrokeJoin(ImpellerStrokeJoin.StrokeJoinRound);

            paint.SetStrokeWidth(s * 0.040f);
            paint.SetColor(ImpellerColor.FromRgb(195, 232, 255).WithAlpha(34));
            builder.DrawPath(beamPath, paint);

            paint.SetStrokeWidth(s * 0.018f);
            paint.SetColor(ImpellerColors.White.WithAlpha(135));
            builder.DrawPath(beamPath, paint);

            paint.SetStrokeWidth(MathF.Max(1.2f, s * 0.008f));
            paint.SetColor(ImpellerColors.White.WithAlpha(248));
            builder.DrawPath(beamPath, paint);
        }

        ReadOnlySpan<ImpellerColor> spectrum =
        [
            ImpellerColor.FromRgb(222, 56, 46),
            ImpellerColor.FromRgb(240, 124, 38),
            ImpellerColor.FromRgb(244, 205, 50),
            ImpellerColor.FromRgb(72, 184, 74),
            ImpellerColor.FromRgb(42, 142, 201),
            ImpellerColor.FromRgb(52, 82, 163),
            ImpellerColor.FromRgb(126, 71, 162)
        ];

        using (var basePb = Impeller.PathBuilderNew())
        {
            basePb.MoveTo(exitTop);
            basePb.LineTo(farTop);
            basePb.LineTo(farBottom);
            basePb.LineTo(exitBottom);
            basePb.Close();
            using var basePath = basePb.TakePathNew(ImpellerFillType.FillTypeNonZero);

            using var baseGrad = Impeller.CreateLinearGradient(
                exitTop,
                exitBottom,
                spectrum,
                [0f, 0.143f, 0.286f, 0.429f, 0.571f, 0.714f, 1f],
                ImpellerTileMode.TileModeClamp);

            rainbowPaint.SetDrawStyle(ImpellerDrawStyle.DrawStyleFill);
            rainbowPaint.SetColorSource(baseGrad);
            builder.DrawPath(basePath, rainbowPaint);
        }

        const int bandCount = 7;
        for (var i = 0; i < bandCount; i++)
        {
            var t0 = i / (float)bandCount;
            var t1 = (i + 1) / (float)bandCount;

            var l0X = exitTopX + (exitBottomX - exitTopX) * t0;
            var l0Y = exitTopY + (exitBottomY - exitTopY) * t0;
            var l1X = exitTopX + (exitBottomX - exitTopX) * t1;
            var l1Y = exitTopY + (exitBottomY - exitTopY) * t1;

            var r0X = farTop.X + (farBottom.X - farTop.X) * t0;
            var r0Y = farTopY + (farBottomY - farTopY) * t0;
            var r1X = farTop.X + (farBottom.X - farTop.X) * t1;
            var r1Y = farTopY + (farBottomY - farTopY) * t1;

            using var bandPb = Impeller.PathBuilderNew();
            bandPb.MoveTo(new ImpellerPoint(l0X, l0Y));
            bandPb.LineTo(new ImpellerPoint(r0X, r0Y));
            bandPb.LineTo(new ImpellerPoint(r1X, r1Y));
            bandPb.LineTo(new ImpellerPoint(l1X, l1Y));
            bandPb.Close();
            using var bandPath = bandPb.TakePathNew(ImpellerFillType.FillTypeNonZero);

            var main = spectrum[i];
            var dark = ImpellerColor.Lerp(main, ImpellerColors.Black, 0.16f);
            var light = ImpellerColor.Lerp(main, ImpellerColors.White, 0.18f);

            using var bandGrad = Impeller.CreateLinearGradient(
                new ImpellerPoint(l0X, l0Y),
                new ImpellerPoint(l1X, l1Y),
                [dark, main, light, main, dark],
                [0f, 0.24f, 0.50f, 0.76f, 1f],
                ImpellerTileMode.TileModeClamp);

            rainbowPaint.SetDrawStyle(ImpellerDrawStyle.DrawStyleFill);
            rainbowPaint.SetColorSource(bandGrad);
            builder.DrawPath(bandPath, rainbowPaint);
        }

        paint.SetDrawStyle(ImpellerDrawStyle.DrawStyleStroke);
        paint.SetStrokeJoin(ImpellerStrokeJoin.StrokeJoinRound);

        paint.SetStrokeWidth(3.2f);
        paint.SetColor(ImpellerColor.FromRgb(125, 218, 248).WithAlpha(105));
        builder.DrawPath(prismPath, paint);

        paint.SetStrokeWidth(1.5f);
        paint.SetColor(ImpellerColor.FromRgb(225, 246, 255).WithAlpha(230));
        builder.DrawPath(prismPath, paint);

        using (var leftEdgePb = Impeller.PathBuilderNew())
        {
            var lx0 = top.X + (left.X - top.X) * 0.42f;
            var ly0 = top.Y + (left.Y - top.Y) * 0.42f;
            var lx1 = top.X + (left.X - top.X) * 0.80f;
            var ly1 = top.Y + (left.Y - top.Y) * 0.80f;

            leftEdgePb.MoveTo(new ImpellerPoint(lx0, ly0));
            leftEdgePb.LineTo(new ImpellerPoint(lx1, ly1));
            using var leftEdge = leftEdgePb.TakePathNew(ImpellerFillType.FillTypeNonZero);

            paint.SetStrokeWidth(2.2f);
            paint.SetColor(ImpellerColors.White.WithAlpha(238));
            builder.DrawPath(leftEdge, paint);
        }

        using (var rightEdgePb = Impeller.PathBuilderNew())
        {
            var rx0 = top.X + (right.X - top.X) * 0.40f;
            var ry0 = top.Y + (right.Y - top.Y) * 0.40f;
            var rx1 = top.X + (right.X - top.X) * 0.82f;
            var ry1 = top.Y + (right.Y - top.Y) * 0.82f;

            rightEdgePb.MoveTo(new ImpellerPoint(rx0, ry0));
            rightEdgePb.LineTo(new ImpellerPoint(rx1, ry1));
            using var rightEdge = rightEdgePb.TakePathNew(ImpellerFillType.FillTypeNonZero);

            paint.SetStrokeWidth(2.2f);
            paint.SetColor(ImpellerColor.FromRgb(180, 240, 255).WithAlpha(224));
            builder.DrawPath(rightEdge, paint);
        }
    }
}