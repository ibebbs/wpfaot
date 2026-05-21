// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace MS.Internal.Interop.DWrite
{
    internal unsafe struct DWRITE_GLYPH_OFFSET
    {
        public float advanceOffset;
        public float ascenderOffset;
    }

    internal unsafe struct DWRITE_GLYPH_RUN
    {
        public IDWriteFontFace* fontFace;
        public float fontEmSize;
        public uint glyphCount;
        public ushort* glyphIndices;
        public float* glyphAdvances;
        public DWRITE_GLYPH_OFFSET* glyphOffsets;
        public int isSideways;
        public uint bidiLevel;
    }

    internal unsafe struct DWRITE_COLOR_GLYPH_RUN
    {
        public DWRITE_GLYPH_RUN glyphRun;
        public void* glyphRunDescription;
        public float baselineOriginX;
        public float baselineOriginY;
        public DWRITE_COLOR_F runColor;
        public ushort paletteIndex;
    }

    internal struct DWRITE_COLOR_F
    {
        public float r;
        public float g;
        public float b;
        public float a;
    }
}
