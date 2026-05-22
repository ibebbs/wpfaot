// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Runtime.InteropServices;

namespace MS.Internal.Interop.DWrite
{
    internal struct D2D_RECT_F
    {
        public float left;
        public float top;
        public float right;
        public float bottom;
    }

    internal struct DWRITE_MATRIX
    {
        public float m11;
        public float m12;
        public float m21;
        public float m22;
        public float dx;
        public float dy;
    }

    /// <summary>Solid colour reference inside a paint tree (sized 28 bytes).</summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    internal struct DWRITE_PAINT_COLOR
    {
        public DWRITE_COLOR_F value;        // 16
        public ushort paletteEntryIndex;    //  2 (+ 2 pad to next 4-align)
        public float alphaMultiplier;       //  4 (offset 20)
        public DWRITE_PAINT_ATTRIBUTES colorAttributes;  // 4 (offset 24)  → total 28
    }

    /// <summary>D2D1_GRADIENT_STOP — 20 bytes (4-byte aligned).</summary>
    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    internal struct D2D1_GRADIENT_STOP
    {
        public float position;
        public DWRITE_COLOR_F color;
    }

    // ---- Per-paint-type bodies. Each is exactly sized to its C++ counterpart. ----

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    internal struct PAINT_LAYERS { public uint childCount; }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    internal struct PAINT_SOLID_GLYPH
    {
        public uint glyphIndex;     //  4
        public DWRITE_PAINT_COLOR color; // 28 → 32
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    internal struct PAINT_LINEAR_GRADIENT
    {
        public uint extendMode;             //  4
        public uint gradientStopCount;      //  4
        public float x0, y0, x1, y1, x2, y2; // 24 → 32
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    internal struct PAINT_RADIAL_GRADIENT
    {
        public uint extendMode;
        public uint gradientStopCount;
        public float x0, y0, radius0, x1, y1, radius1; // → 32
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    internal struct PAINT_SWEEP_GRADIENT
    {
        public uint extendMode;
        public uint gradientStopCount;
        public float centerX, centerY, startAngle, endAngle; // → 24
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    internal struct PAINT_GLYPH { public uint glyphIndex; }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    internal struct PAINT_COLOR_GLYPH
    {
        public uint glyphIndex;
        public D2D_RECT_F clipBox; // → 20
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    internal struct PAINT_COMPOSITE { public DWRITE_COLOR_COMPOSITE_MODE mode; }

    /// <summary>
    /// Mirrors DWRITE_PAINT_ELEMENT from dwrite_3.h. Explicit field offsets implement the C union:
    /// every paint-type body shares offset 4. Total size is the max of the bodies (32) plus paintType (4) = 36 bytes.
    /// </summary>
    [StructLayout(LayoutKind.Explicit, Size = 36)]
    internal struct DWRITE_PAINT_ELEMENT
    {
        [FieldOffset(0)] public DWRITE_PAINT_TYPE paintType;
        [FieldOffset(4)] public PAINT_LAYERS layers;
        [FieldOffset(4)] public PAINT_SOLID_GLYPH solidGlyph;
        [FieldOffset(4)] public DWRITE_PAINT_COLOR solid;
        [FieldOffset(4)] public PAINT_LINEAR_GRADIENT linearGradient;
        [FieldOffset(4)] public PAINT_RADIAL_GRADIENT radialGradient;
        [FieldOffset(4)] public PAINT_SWEEP_GRADIENT sweepGradient;
        [FieldOffset(4)] public PAINT_GLYPH glyph;
        [FieldOffset(4)] public PAINT_COLOR_GLYPH colorGlyph;
        [FieldOffset(4)] public DWRITE_MATRIX transform;
        [FieldOffset(4)] public PAINT_COMPOSITE composite;
    }

    [System.Flags]
    internal enum DWRITE_GLYPH_IMAGE_FORMATS
    {
        DWRITE_GLYPH_IMAGE_FORMATS_NONE = 0x00,
        DWRITE_GLYPH_IMAGE_FORMATS_TRUETYPE = 0x01,
        DWRITE_GLYPH_IMAGE_FORMATS_CFF = 0x02,
        DWRITE_GLYPH_IMAGE_FORMATS_COLR = 0x04,
        DWRITE_GLYPH_IMAGE_FORMATS_SVG = 0x08,
        DWRITE_GLYPH_IMAGE_FORMATS_PNG = 0x10,
        DWRITE_GLYPH_IMAGE_FORMATS_JPEG = 0x20,
        DWRITE_GLYPH_IMAGE_FORMATS_TIFF = 0x40,
        DWRITE_GLYPH_IMAGE_FORMATS_PREMULTIPLIED_B8G8R8A8 = 0x80,
        DWRITE_GLYPH_IMAGE_FORMATS_COLR_PAINT_TREE = 0x100,
    }
}
