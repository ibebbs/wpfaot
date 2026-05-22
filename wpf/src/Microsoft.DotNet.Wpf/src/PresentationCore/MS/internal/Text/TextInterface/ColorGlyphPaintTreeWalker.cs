// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// COLRv1 paint-tree walker. v3: paint-tree coords are in EMs (per dwrite_3.h clipBox docs);
// v2: alpha is read straight from value.a (alphaMultiplier already applied by the SDK).

#nullable enable annotations

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using MS.Internal.Interop.DWrite;

namespace MS.Internal.Text.TextInterface
{
    /// <summary>
    /// Walks a single glyph's COLRv1 paint tree (via IDWritePaintReader) and emits a frozen
    /// WPF <see cref="Drawing"/> positioned in glyph-local DIP coordinates with the baseline
    /// at the origin. The caller is responsible for translating the result to the glyph's
    /// baseline position in the GlyphRun.
    ///
    /// Coordinate convention: IDWritePaintReader returns coordinates in EM units (Y-up).
    /// dwrite_3.h documents the clipBox as "in ems" and the same convention applies to
    /// gradient endpoints and PaintTransform translations. WPF coordinates are DIPs (Y-down).
    /// Conversion: (em_x, em_y) → (em_x * fontEmSize, -em_y * fontEmSize).
    ///
    /// Limitations of this initial implementation (acceptable for most Segoe UI Emoji
    /// glyphs but worth knowing):
    ///  • PaintTransform is treated as identity (subtree walked as-is).
    ///  • PaintComposite uses Porter-Duff SRC_OVER; alternate blend modes are not honoured.
    ///  • PaintSweepGradient is approximated by the midpoint stop colour as a SolidColorBrush.
    ///  • PaintLinearGradient ignores the rotation point (x2, y2) and uses just P0→P1.
    /// </summary>
    internal sealed class ColorGlyphPaintTreeWalker
    {
        // Stack-allocated DWRITE_PAINT_ELEMENT to pass to the paint reader. Sized 36 bytes
        // (4 paintType + 32 union); see DWRITE_PAINT_ELEMENT.cs.
        private const int PAINT_ELEMENT_SIZE = 36;

        private readonly System.Windows.Media.GlyphTypeface _typeface;
        private readonly double _fontEmSize; // DIPs per em — the multiplier from em-units to DIPs.

        // Within one paint-tree walk the same glyph index is often referenced by many
        // PaintGlyph operations (e.g. the smiley body shape with 15+ gradient overlays).
        // Cache the geometry so ComputeGlyphOutline runs once per unique sub-glyph per walk.
        private Dictionary<uint, Geometry>? _outlineCache;

        internal ColorGlyphPaintTreeWalker(System.Windows.Media.GlyphTypeface typeface, double fontEmSize)
        {
            _typeface = typeface;
            _fontEmSize = fontEmSize;
        }

        /// <summary>
        /// Reads the glyph's paint tree from <paramref name="reader"/> and returns a frozen
        /// Drawing positioned with the baseline at (0,0). Returns null when the glyph has no
        /// COLRv1 representation (the caller should then fall back to COLRv0 or monochrome).
        /// </summary>
        internal unsafe System.Windows.Media.Drawing? BuildGlyphDrawing(IDWritePaintReader* reader, uint glyphIndex)
        {
            long startTicks = Stopwatch.GetTimestamp();
            try
            {
                DWRITE_PAINT_ELEMENT element = default;
                D2D_RECT_F clipBox = default;
                int hr = reader->SetCurrentGlyph(glyphIndex, &element, PAINT_ELEMENT_SIZE, &clipBox, null);
                if (hr != 0)
                {
                    if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"BuildGlyphDrawing(glyph={glyphIndex}): SetCurrentGlyph hr=0x{hr:X}");
                    return null;
                }
                if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"BuildGlyphDrawing(glyph={glyphIndex}): root={element.paintType}, clipBox=({clipBox.left},{clipBox.top},{clipBox.right},{clipBox.bottom}), em={_fontEmSize}");
                if (element.paintType == DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_NONE) return null;

                ColorEmojiPerf.IncBuildGlyph();

                var group = new DrawingGroup();
                using (var dc = group.Open())
                {
                    Geometry? clipGeometry = null;
                    if (!IsEmptyRect(clipBox))
                    {
                        clipGeometry = new RectangleGeometry(ToDipRect(clipBox));
                        clipGeometry.Freeze();
                        dc.PushClip(clipGeometry);
                    }

                    WalkPaintElement(reader, ref element, dc);

                    if (clipGeometry != null) dc.Pop();
                }
                group.Freeze();
                if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"BuildGlyphDrawing(glyph={glyphIndex}): result bounds={group.Bounds}");
                return group;
            }
            finally
            {
                ColorEmojiPerf.AddBuildTicks(Stopwatch.GetTimestamp() - startTicks);
            }
        }

        /// <summary>
        /// Reader is currently positioned on <paramref name="element"/>. Emits the corresponding
        /// drawing into <paramref name="dc"/> and leaves the reader at the same position (every
        /// child traversal is matched by a MoveToParent).
        /// </summary>
        private unsafe void WalkPaintElement(IDWritePaintReader* reader, ref DWRITE_PAINT_ELEMENT element, DrawingContext dc)
        {
            ColorEmojiPerf.IncPaintElement();
            if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"  WalkPaintElement: {element.paintType}");
            switch (element.paintType)
            {
                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_LAYERS:
                    WalkLayers(reader, element.layers.childCount, dc);
                    break;

                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_SOLID_GLYPH:
                    {
                        if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"    SOLID_GLYPH: glyph={element.solidGlyph.glyphIndex} value=({element.solidGlyph.color.value.r:F2},{element.solidGlyph.color.value.g:F2},{element.solidGlyph.color.value.b:F2},{element.solidGlyph.color.value.a:F2}) palIx={element.solidGlyph.color.paletteEntryIndex} mult={element.solidGlyph.color.alphaMultiplier:F3} attr={element.solidGlyph.color.colorAttributes}");
                        var brush = SolidBrush(element.solidGlyph.color);
                        EmitGlyphFill(element.solidGlyph.glyphIndex, brush, dc);
                    }
                    break;

                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_GLYPH:
                    {
                        uint shapeGlyph = element.glyph.glyphIndex;
                        if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"    GLYPH: glyph={shapeGlyph} (reading child brush)");
                        Brush? brush = ReadChildAsBrush(reader);
                        if (brush != null)
                            EmitGlyphFill(shapeGlyph, brush, dc);
                        else
                            if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"    GLYPH: ReadChildAsBrush returned null");
                    }
                    break;

                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_COLOR_GLYPH:
                    {
                        Geometry? clipGeometry = null;
                        if (!IsEmptyRect(element.colorGlyph.clipBox))
                        {
                            clipGeometry = new RectangleGeometry(ToDipRect(element.colorGlyph.clipBox));
                            clipGeometry.Freeze();
                            dc.PushClip(clipGeometry);
                        }

                        if (TryMoveToFirstChild(reader, out var refElement))
                        {
                            WalkPaintElement(reader, ref refElement, dc);
                            reader->MoveToParent();
                        }

                        if (clipGeometry != null) dc.Pop();
                    }
                    break;

                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_TRANSFORM:
                    // The paint reader hands us matrices in D2D Y-down convention already
                    // (see EmPointToDip note). Apply m11..m22 directly; only the translation
                    // needs the em→DIP scale.
                    {
                        var m = element.transform;
                        var matrixDip = new Matrix(
                            m.m11, m.m12,
                            m.m21, m.m22,
                            m.dx * _fontEmSize, m.dy * _fontEmSize);
                        var transform = new MatrixTransform(matrixDip);
                        transform.Freeze();
                        if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"    TRANSFORM: m=[{m.m11:F3},{m.m12:F3},{m.m21:F3},{m.m22:F3}] t=({m.dx:F3},{m.dy:F3})em → matrixDip={matrixDip}");
                        dc.PushTransform(transform);

                        if (TryMoveToFirstChild(reader, out var child))
                        {
                            WalkPaintElement(reader, ref child, dc);
                            reader->MoveToParent();
                        }

                        dc.Pop();
                    }
                    break;

                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_COMPOSITE:
                    {
                        // src then dst, both painted in order. Blend modes other than SRC_OVER are
                        // approximated as SRC_OVER (overlay) which gives reasonable results for the
                        // majority of Segoe UI Emoji glyphs.
                        if (TryMoveToFirstChild(reader, out var src))
                        {
                            WalkPaintElement(reader, ref src, dc);
                            if (TryMoveToNextSibling(reader, out var dst))
                            {
                                WalkPaintElement(reader, ref dst, dc);
                            }
                            reader->MoveToParent();
                        }
                    }
                    break;

                // Solid/Gradient elements can appear as direct children of PaintGlyph (handled in
                // ReadChildAsBrush) — they aren't expected at this level, but treat as no-op.
                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_SOLID:
                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_LINEAR_GRADIENT:
                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_RADIAL_GRADIENT:
                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_SWEEP_GRADIENT:
                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_NONE:
                    break;
            }
        }

        private unsafe void WalkLayers(IDWritePaintReader* reader, uint childCount, DrawingContext dc)
        {
            if (childCount == 0) return;
            if (!TryMoveToFirstChild(reader, out var child)) return;
            for (uint i = 0; ; i++)
            {
                WalkPaintElement(reader, ref child, dc);
                if (i + 1 >= childCount) break;
                if (!TryMoveToNextSibling(reader, out child)) break;
            }
            reader->MoveToParent();
        }

        private void EmitGlyphFill(uint glyphIndex, Brush brush, DrawingContext dc)
        {
            // Get the glyph outline at the rendering em size: the resulting Geometry is in
            // glyph-local DIPs with the baseline at (0, 0) and Y-down (WPF) convention.
            if (glyphIndex > ushort.MaxValue)
            {
                if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"  EmitGlyphFill skipped: glyphIndex {glyphIndex} > ushort.MaxValue");
                return;
            }
            try
            {
                Geometry? outline = GetCachedGlyphOutline(glyphIndex);
                if (outline == null) return;
                if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"  EmitGlyphFill: glyph {glyphIndex}, brush={brush.GetType().Name}");
                dc.DrawGeometry(brush, pen: null, outline);
            }
            catch (Exception ex)
            {
                if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"  EmitGlyphFill: glyph {glyphIndex} threw {ex.GetType().Name}: {ex.Message}");
            }
        }

        /// <summary>
        /// Returns the cached <see cref="Geometry"/> for the given sub-glyph index at this
        /// walker's em-size, computing and caching it on first encounter. The cache is the
        /// walker's own instance state, so it amortises ComputeGlyphOutline across all the
        /// PaintGlyph operations within one paint-tree walk.
        /// </summary>
        private Geometry? GetCachedGlyphOutline(uint glyphIndex)
        {
            _outlineCache ??= new Dictionary<uint, Geometry>(8);
            if (_outlineCache.TryGetValue(glyphIndex, out var cached))
            {
                ColorEmojiPerf.IncOutlineCacheHit();
                return cached;
            }
            ColorEmojiPerf.IncOutlineCacheMiss();
            long t0 = Stopwatch.GetTimestamp();
            Geometry outline = _typeface.ComputeGlyphOutline((ushort)glyphIndex, sideways: false, renderingEmSize: _fontEmSize);
            ColorEmojiPerf.AddOutlineTicks(Stopwatch.GetTimestamp() - t0);
            if (outline == null)
            {
                if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"  GetCachedGlyphOutline: ComputeGlyphOutline({glyphIndex}) returned null");
                return null;
            }
            if (!outline.IsFrozen) outline.Freeze();
            _outlineCache[glyphIndex] = outline;
            return outline;
        }

        /// <summary>
        /// Resolves the current paint element's first child to a WPF Brush. Returns null when
        /// the child is not a fillable type. Threads a Matrix accumulator through any
        /// PAINT_TRANSFORM elements inside the brush subtree so gradient endpoints are
        /// correctly positioned relative to the glyph.
        /// </summary>
        private unsafe Brush? ReadChildAsBrush(IDWritePaintReader* reader)
        {
            if (!TryMoveToFirstChild(reader, out var fill)) return null;
            try
            {
                return ResolveBrush(reader, ref fill, Matrix.Identity);
            }
            finally
            {
                reader->MoveToParent();
            }
        }

        /// <summary>
        /// Reader is positioned on a brush-producing element. Returns a frozen WPF Brush.
        /// <paramref name="brushTransform"/> is the em-space transform that should be applied to
        /// the gradient's coordinates before em→DIP conversion. PaintTransform elements within
        /// the brush subtree multiply into this accumulator.
        /// </summary>
        private unsafe Brush? ResolveBrush(IDWritePaintReader* reader, ref DWRITE_PAINT_ELEMENT element, Matrix brushTransform)
        {
            if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"    ResolveBrush: {element.paintType}");
            switch (element.paintType)
            {
                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_SOLID:
                    if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"      SOLID: value=({element.solid.value.r:F2},{element.solid.value.g:F2},{element.solid.value.b:F2},{element.solid.value.a:F2}) palIx={element.solid.paletteEntryIndex} mult={element.solid.alphaMultiplier:F3} attr={element.solid.colorAttributes}");
                    return SolidBrush(element.solid);

                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_LINEAR_GRADIENT:
                    return LinearBrush(reader, in element.linearGradient, brushTransform);

                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_RADIAL_GRADIENT:
                    return RadialBrush(reader, in element.radialGradient, brushTransform);

                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_SWEEP_GRADIENT:
                    return SweepBrushApprox(reader, in element.sweepGradient);

                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_TRANSFORM:
                    // Compose this transform into the brush-side accumulator. DWRITE_MATRIX
                    // {m11,m12,m21,m22,dx,dy} aligns with WPF Matrix {M11,M12,M21,M22,OffX,OffY}.
                    // Composition: child coords are transformed by the inner matrix first, then by
                    // any outer accumulator. In WPF row-vector convention that's inner * outer.
                    {
                        var m = element.transform;
                        var local = new Matrix(m.m11, m.m12, m.m21, m.m22, m.dx, m.dy);
                        var composed = local * brushTransform;
                        if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"      TRANSFORM (brush): m=[{m.m11:F3},{m.m12:F3},{m.m21:F3},{m.m22:F3}] t=({m.dx:F3},{m.dy:F3})em → composed={composed}");
                        if (TryMoveToFirstChild(reader, out var trChild))
                        {
                            var b = ResolveBrush(reader, ref trChild, composed);
                            reader->MoveToParent();
                            return b;
                        }
                    }
                    return null;

                case DWRITE_PAINT_TYPE.DWRITE_PAINT_TYPE_COMPOSITE:
                    // Use the first child (source) as the brush.
                    if (TryMoveToFirstChild(reader, out var src))
                    {
                        var b = ResolveBrush(reader, ref src, brushTransform);
                        reader->MoveToParent();
                        return b;
                    }
                    return null;

                default:
                    return null;
            }
        }

        private SolidColorBrush SolidBrush(DWRITE_PAINT_COLOR c)
        {
            ColorEmojiPerf.IncBrushBuilt();
            var argb = ToArgb(c);
            byte a = (byte)((argb >> 24) & 0xFF);
            byte r = (byte)((argb >> 16) & 0xFF);
            byte g = (byte)((argb >> 8) & 0xFF);
            byte b = (byte)(argb & 0xFF);
            var brush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(a, r, g, b));
            brush.Freeze();
            return brush;
        }

        private unsafe LinearGradientBrush LinearBrush(IDWritePaintReader* reader, in PAINT_LINEAR_GRADIENT g, Matrix brushTransform)
        {
            ColorEmojiPerf.IncBrushBuilt();
            // Gradient endpoints are in EM units (Y-up per OpenType COLR spec). Pre-multiply
            // by the brush-side PaintTransform accumulator (still in em-space), THEN convert to
            // DIPs with Y-flip.
            var p0 = brushTransform.Transform(new Point(g.x0, g.y0));
            var p1 = brushTransform.Transform(new Point(g.x1, g.y1));
            var startPoint = EmPointToDip(p0);
            var endPoint = EmPointToDip(p1);

            var stops = ReadGradientStops(reader, g.gradientStopCount);
            if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"      LinearBrush: em({g.x0:F3},{g.y0:F3})→({g.x1:F3},{g.y1:F3}) xformed em({p0.X:F3},{p0.Y:F3})→({p1.X:F3},{p1.Y:F3}) DIP{startPoint}→{endPoint} stops={stops.Count}");
            var brush = new LinearGradientBrush(stops, startPoint, endPoint)
            {
                MappingMode = BrushMappingMode.Absolute,
                SpreadMethod = ToSpreadMethod(g.extendMode),
            };
            brush.Freeze();
            return brush;
        }

        private unsafe RadialGradientBrush RadialBrush(IDWritePaintReader* reader, in PAINT_RADIAL_GRADIENT g, Matrix brushTransform)
        {
            ColorEmojiPerf.IncBrushBuilt();
            // Em-space coords (Y-up) → DIP (Y-down). The brush-side PaintTransform maps the
            // canonical gradient frame onto the glyph; we apply it to centre/origin and use
            // the matrix's scale to also scale the radius.
            var endCenterEm = brushTransform.Transform(new Point(g.x1, g.y1));
            var startCenterEm = brushTransform.Transform(new Point(g.x0, g.y0));
            var center = EmPointToDip(endCenterEm);
            var origin = EmPointToDip(startCenterEm);

            // Radius scale: average of |M11| and |M22| (handles uniform scale correctly; modest
            // approximation for non-uniform scale or shear).
            double radiusScale = (Math.Abs(brushTransform.M11) + Math.Abs(brushTransform.M22)) * 0.5;
            if (radiusScale <= 0) radiusScale = 1.0;
            double radius = g.radius1 * radiusScale * _fontEmSize;

            var stops = ReadGradientStops(reader, g.gradientStopCount);
            if (ColrV1Diagnostics.Enabled) ColrV1Diagnostics.Log($"      RadialBrush: em c=({g.x1:F3},{g.y1:F3}) r={g.radius1:F3} xformed em=({endCenterEm.X:F3},{endCenterEm.Y:F3}) r×{radiusScale:F3} → DIP center={center} radius={radius:F2} stops={stops.Count}");
            var brush = new RadialGradientBrush(stops)
            {
                MappingMode = BrushMappingMode.Absolute,
                Center = center,
                GradientOrigin = origin,
                RadiusX = radius,
                RadiusY = radius,
                SpreadMethod = ToSpreadMethod(g.extendMode),
            };
            brush.Freeze();
            return brush;
        }

        // Em-space point → glyph-local DIP. The paint reader normalises every coordinate to
        // D2D Y-DOWN convention (proven empirically: clipBox returns top<bottom; brush-side
        // PaintTransform matrices carry det=-1, i.e., a Y-flip is baked into the transform
        // itself, so its output is already Y-down). No additional Y-flip is needed here.
        private System.Windows.Point EmPointToDip(System.Windows.Point pEm)
            => new System.Windows.Point(pEm.X * _fontEmSize, pEm.Y * _fontEmSize);

        private unsafe Brush SweepBrushApprox(IDWritePaintReader* reader, in PAINT_SWEEP_GRADIENT g)
        {
            // WPF has no sweep gradient. Pick the middle stop's colour as a solid approximation.
            var stops = ReadGradientStops(reader, g.gradientStopCount);
            if (stops.Count == 0)
            {
                var fallback = new SolidColorBrush(Colors.Black);
                fallback.Freeze();
                return fallback;
            }
            var mid = stops[stops.Count / 2].Color;
            var brush = new SolidColorBrush(mid);
            brush.Freeze();
            return brush;
        }

        private unsafe GradientStopCollection ReadGradientStops(IDWritePaintReader* reader, uint count)
        {
            if (count == 0) return new GradientStopCollection();
            var raw = new D2D1_GRADIENT_STOP[count];
            fixed (D2D1_GRADIENT_STOP* p = raw)
            {
                reader->GetGradientStops(0, count, p);
            }
            var stops = new GradientStopCollection((int)count);
            for (uint i = 0; i < count; i++)
            {
                var c = raw[i].color;
                byte a = ClampByteFloat(c.a);
                byte r = ClampByteFloat(c.r);
                byte g = ClampByteFloat(c.g);
                byte b = ClampByteFloat(c.b);
                stops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(a, r, g, b), raw[i].position));
            }
            stops.Freeze();
            return stops;
        }

        private Rect ToDipRect(D2D_RECT_F r)
        {
            // D2D_RECT_F is in Y-DOWN convention (top < bottom on screen). Empirically
            // confirmed by clipBox values from SetCurrentGlyph (e.g., top=-0.86, bottom=+0.14)
            // — top is the smaller Y, i.e., the upper edge above the baseline. Do NOT Y-flip;
            // just scale em→DIP.
            double left = r.left * _fontEmSize;
            double top = r.top * _fontEmSize;
            double right = r.right * _fontEmSize;
            double bottom = r.bottom * _fontEmSize;
            double minX = Math.Min(left, right);
            double minY = Math.Min(top, bottom);
            double w = Math.Abs(right - left);
            double h = Math.Abs(bottom - top);
            return new Rect(minX, minY, w, h);
        }

        private static bool IsEmptyRect(D2D_RECT_F r)
            => r.left == 0 && r.top == 0 && r.right == 0 && r.bottom == 0;

        private static GradientSpreadMethod ToSpreadMethod(uint extendMode)
            => extendMode switch
            {
                0 => GradientSpreadMethod.Pad,     // D2D1_EXTEND_MODE_CLAMP
                1 => GradientSpreadMethod.Repeat,  // D2D1_EXTEND_MODE_WRAP
                2 => GradientSpreadMethod.Reflect, // D2D1_EXTEND_MODE_MIRROR
                _ => GradientSpreadMethod.Pad,
            };

        private static uint ToArgb(DWRITE_PAINT_COLOR c)
        {
            // Per dwrite_3.h, c.value is the colour AFTER alphaMultiplier has been applied to
            // the palette lookup. Do NOT multiply again — that double-applies the alpha and
            // (in the common case where alphaMultiplier != 1.0) turns the whole brush invisible.
            byte a = ClampByteFloat(c.value.a);
            byte r = ClampByteFloat(c.value.r);
            byte g = ClampByteFloat(c.value.g);
            byte b = ClampByteFloat(c.value.b);
            return ((uint)a << 24) | ((uint)r << 16) | ((uint)g << 8) | b;
        }

        private static byte ClampByteFloat(float v)
        {
            if (float.IsNaN(v) || v <= 0f) return 0;
            if (v >= 1f) return 255;
            return (byte)(v * 255f + 0.5f);
        }

        private static unsafe bool TryMoveToFirstChild(IDWritePaintReader* reader, out DWRITE_PAINT_ELEMENT element)
        {
            DWRITE_PAINT_ELEMENT e = default;
            int hr = reader->MoveToFirstChild(&e, PAINT_ELEMENT_SIZE);
            element = e;
            return hr == 0;
        }

        private static unsafe bool TryMoveToNextSibling(IDWritePaintReader* reader, out DWRITE_PAINT_ELEMENT element)
        {
            DWRITE_PAINT_ELEMENT e = default;
            int hr = reader->MoveToNextSibling(&e, PAINT_ELEMENT_SIZE);
            element = e;
            return hr == 0;
        }
    }
}
