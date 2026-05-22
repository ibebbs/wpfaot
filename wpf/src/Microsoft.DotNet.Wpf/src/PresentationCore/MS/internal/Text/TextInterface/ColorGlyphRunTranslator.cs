// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#nullable enable annotations

using System.Collections.Generic;
using MS.Internal.Interop.DWrite;

namespace MS.Internal.Text.TextInterface
{
    /// <summary>
    /// A single color layer produced by IDWriteFactory2::TranslateColorGlyphRun. Layers are
    /// flattened into per-layer monochrome runs that go through the existing alpha-texture
    /// renderer; the layer's <see cref="ArgbColor"/> overrides the foreground brush unless
    /// <see cref="UseForegroundColor"/> is true (palette index 0xFFFF in COLR/CPAL).
    /// </summary>
    internal sealed class ColorGlyphRunLayer
    {
        internal ushort[] GlyphIndices = null!;
        internal float[] GlyphAdvances = null!;
        /// <summary>Length is GlyphIndices.Length * 2 (interleaved X,Y per glyph). Null when the run has no offsets.</summary>
        internal float[]? GlyphOffsets;
        internal uint ArgbColor;
        internal bool UseForegroundColor;
    }

    /// <summary>
    /// Wraps IDWriteFactory2::TranslateColorGlyphRun. Returns null when the run has no color
    /// layers (DWRITE_E_NOCOLOR) or when the underlying factory does not implement IDWriteFactory2;
    /// callers should then render the run as a single monochrome layer.
    /// </summary>
    internal static unsafe class ColorGlyphRunTranslator
    {
        // IDWriteFactory2 IID: 0439fc60-ca44-4994-8dee-3a9af7b732ec
        private static readonly Guid IID_IDWriteFactory2 = new Guid(
            0x0439fc60, 0xca44, 0x4994, 0x8d, 0xee, 0x3a, 0x9a, 0xf7, 0xb7, 0x32, 0xec);

        // IDWriteFontFace2 IID: d8b768ff-64bc-4e66-982b-ec8e87f693f7
        private static readonly Guid IID_IDWriteFontFace2 = new Guid(
            0xd8b768ff, 0x64bc, 0x4e66, 0x98, 0x2b, 0xec, 0x8e, 0x87, 0xf6, 0x93, 0xf7);

        // IDWriteFontFace7 IID: 3945B85B-BC95-40F7-B72C-8B73BFC7E13B (Win11 22H2+)
        private static readonly Guid IID_IDWriteFontFace7 = new Guid(
            0x3945B85B, 0xBC95, 0x40F7, 0xB7, 0x2C, 0x8B, 0x73, 0xBF, 0xC7, 0xE1, 0x3B);

        // DWRITE_E_NOCOLOR — returned by TranslateColorGlyphRun when the run has no color tables.
        private const int DWRITE_E_NOCOLOR = unchecked((int)0x88985003);

        /// <summary>
        /// Attempts to obtain a COLRv1 paint reader via IDWriteFontFace7::CreatePaintReader.
        /// Returns IntPtr.Zero when the OS doesn't expose IDWriteFontFace7 (pre-Win11 22H2),
        /// the font doesn't have a COLR paint tree, or the paint feature level is below v1.
        /// Caller owns the returned reader and must Release() when finished.
        /// </summary>
        internal static IntPtr TryCreatePaintReader(void* fontFace)
        {
            if (fontFace == null) return IntPtr.Zero;

            IDWriteFontFace7* face7 = null;
            Guid iid = IID_IDWriteFontFace7;
            int hr = ((IDWriteFontFace*)fontFace)->QueryInterface(&iid, (void**)&face7);
            if (hr != 0 || face7 == null) return IntPtr.Zero;

            try
            {
                var level = face7->GetPaintFeatureLevel(
                    DWRITE_GLYPH_IMAGE_FORMATS.DWRITE_GLYPH_IMAGE_FORMATS_COLR_PAINT_TREE);
                if ((int)level < (int)DWRITE_PAINT_FEATURE_LEVEL.DWRITE_PAINT_FEATURE_LEVEL_COLR_V1)
                    return IntPtr.Zero;

                IDWritePaintReader* reader = null;
                hr = face7->CreatePaintReader(
                    DWRITE_GLYPH_IMAGE_FORMATS.DWRITE_GLYPH_IMAGE_FORMATS_COLR_PAINT_TREE,
                    DWRITE_PAINT_FEATURE_LEVEL.DWRITE_PAINT_FEATURE_LEVEL_COLR_V1,
                    &reader);
                if (hr != 0 || reader == null) return IntPtr.Zero;

                return (IntPtr)reader;
            }
            finally
            {
                face7->Release();
            }
        }

        /// <summary>Releases an IDWritePaintReader* previously returned by TryCreatePaintReader.</summary>
        internal static void ReleasePaintReader(IntPtr paintReader)
        {
            if (paintReader == IntPtr.Zero) return;
            var reader = (IDWritePaintReader*)paintReader.ToPointer();
            reader->Release();
        }

        /// <summary>Probes IDWriteFontFace2::IsColorFont. fontFace is a raw IDWriteFontFace*.</summary>
        internal static bool IsColorFont(void* fontFace)
        {
            if (fontFace == null) return false;
            IDWriteFontFace2* fontFace2 = null;
            Guid iid = IID_IDWriteFontFace2;
            int hr = ((IDWriteFontFace*)fontFace)->QueryInterface(&iid, (void**)&fontFace2);
            if (hr != 0 || fontFace2 == null) return false;
            try
            {
                return fontFace2->IsColorFont() != 0;
            }
            finally
            {
                fontFace2->Release();
            }
        }

        /// <summary>
        /// Decomposes the run via IDWriteFactory2::TranslateColorGlyphRun. <paramref name="factory"/>
        /// and <paramref name="fontFace"/> are raw IDWriteFactory*/IDWriteFontFace* pointers.
        /// </summary>
        internal static List<ColorGlyphRunLayer>? TryTranslate(
            void* factory,
            void* fontFace,
            float baselineOriginX,
            float baselineOriginY,
            float fontEmSize,
            int glyphCount,
            ushort[] glyphIndices,
            float[] glyphAdvances,
            float[]? glyphOffsets,
            uint bidiLevel,
            bool isSideways,
            DWRITE_MEASURING_MODE measuringMode)
        {
            if (factory == null || fontFace == null || glyphCount == 0)
                return null;

            // Probe IDWriteFactory2; bail without decomposition if the OS DWrite is too old.
            IDWriteFactory2* factory2 = null;
            Guid iid = IID_IDWriteFactory2;
            int hr = ((IDWriteFactory*)factory)->QueryInterface(&iid, (void**)&factory2);
            if (hr != 0 || factory2 == null) return null;

            try
            {
                fixed (ushort* pIndices = glyphIndices)
                fixed (float* pAdvances = glyphAdvances)
                fixed (float* pOffsets = glyphOffsets)
                {
                    DWRITE_GLYPH_RUN run;
                    run.fontFace = (IDWriteFontFace*)fontFace;
                    run.fontEmSize = fontEmSize;
                    run.glyphCount = (uint)glyphCount;
                    run.glyphIndices = pIndices;
                    run.glyphAdvances = pAdvances;
                    run.glyphOffsets = (DWRITE_GLYPH_OFFSET*)pOffsets;
                    run.isSideways = isSideways ? 1 : 0;
                    run.bidiLevel = bidiLevel;

                    IDWriteColorGlyphRunEnumerator* enumerator = null;
                    hr = factory2->TranslateColorGlyphRun(
                        baselineOriginX,
                        baselineOriginY,
                        &run,
                        glyphRunDescription: null,
                        measuringMode,
                        worldToDeviceTransform: null,
                        paletteIndex: 0,
                        &enumerator);

                    if (hr == DWRITE_E_NOCOLOR)
                    {
                        return null;
                    }
                    if (hr != 0 || enumerator == null)
                    {
                        return null;
                    }

                    try
                    {
                        var layers = new List<ColorGlyphRunLayer>(4);
                        while (true)
                        {
                            int hasRun = 0;
                            if (enumerator->MoveNext(&hasRun) != 0 || hasRun == 0)
                                break;

                            DWRITE_COLOR_GLYPH_RUN* colorRun = null;
                            if (enumerator->GetCurrentRun(&colorRun) != 0 || colorRun == null)
                                break;

                            layers.Add(CopyLayer(colorRun));
                        }
                        return layers.Count == 0 ? null : layers;
                    }
                    finally
                    {
                        enumerator->Release();
                    }
                }
            }
            finally
            {
                factory2->Release();
            }
        }

        private static ColorGlyphRunLayer CopyLayer(DWRITE_COLOR_GLYPH_RUN* colorRun)
        {
            uint count = colorRun->glyphRun.glyphCount;
            var indices = new ushort[count];
            var advances = new float[count];

            for (uint i = 0; i < count; i++)
            {
                indices[i] = colorRun->glyphRun.glyphIndices[i];
                advances[i] = colorRun->glyphRun.glyphAdvances[i];
            }

            float[]? offsets = null;
            if (colorRun->glyphRun.glyphOffsets != null)
            {
                offsets = new float[count * 2];
                for (uint i = 0; i < count; i++)
                {
                    offsets[2 * i] = colorRun->glyphRun.glyphOffsets[i].advanceOffset;
                    offsets[2 * i + 1] = colorRun->glyphRun.glyphOffsets[i].ascenderOffset;
                }
            }

            // paletteIndex 0xFFFF means "use the run's foreground color" — runColor is unspecified in that case.
            bool useForegroundColor = colorRun->paletteIndex == 0xFFFF;
            uint argb = useForegroundColor ? 0u : PackArgb(colorRun->runColor);

            return new ColorGlyphRunLayer
            {
                GlyphIndices = indices,
                GlyphAdvances = advances,
                GlyphOffsets = offsets,
                ArgbColor = argb,
                UseForegroundColor = useForegroundColor,
            };
        }

        private static uint PackArgb(DWRITE_COLOR_F c)
        {
            // DWRITE_COLOR_F components are 0..1; clamp + scale to 8-bit ARGB.
            uint a = ClampByte(c.a);
            uint r = ClampByte(c.r);
            uint g = ClampByte(c.g);
            uint b = ClampByte(c.b);
            return (a << 24) | (r << 16) | (g << 8) | b;
        }

        private static uint ClampByte(float v)
        {
            if (float.IsNaN(v) || v <= 0f) return 0;
            if (v >= 1f) return 255;
            return (uint)(v * 255f + 0.5f);
        }
    }
}
