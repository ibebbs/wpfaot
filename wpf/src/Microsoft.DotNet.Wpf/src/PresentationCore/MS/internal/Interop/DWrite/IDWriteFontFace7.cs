// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Runtime.CompilerServices;

namespace MS.Internal.Interop.DWrite
{
    /// <summary>
    /// Extends IDWriteFontFace6 with the COLRv1 paint-tree entry points
    /// (GetPaintFeatureLevel + CreatePaintReader). Available on Windows 11 22H2+.
    ///
    /// Vtbl layout (3 IUnknown + 15 FontFace + 12 FontFace1 + 5 FontFace2 + 14 FontFace3
    /// + 4 FontFace4 + 5 FontFace5 + 2 FontFace6 + 2 FontFace7):
    ///   ...
    ///   60: GetPaintFeatureLevel(DWRITE_GLYPH_IMAGE_FORMATS) -> DWRITE_PAINT_FEATURE_LEVEL
    ///   61: CreatePaintReader(DWRITE_GLYPH_IMAGE_FORMATS, DWRITE_PAINT_FEATURE_LEVEL, IDWritePaintReader**)
    /// IID: 3945B85B-BC95-40F7-B72C-8B73BFC7E13B.
    /// </summary>
    internal unsafe struct IDWriteFontFace7 : IUnknown
    {
        public void** lpVtbl;

        public int QueryInterface(Guid* riid, void** ppvObject)
            => ((delegate* unmanaged<IDWriteFontFace7*, Guid*, void**, int>)(lpVtbl[0]))((IDWriteFontFace7*)Unsafe.AsPointer(ref this), riid, ppvObject);

        public uint AddRef()
            => ((delegate* unmanaged<IDWriteFontFace7*, uint>)(lpVtbl[1]))((IDWriteFontFace7*)Unsafe.AsPointer(ref this));

        public uint Release()
            => ((delegate* unmanaged<IDWriteFontFace7*, uint>)(lpVtbl[2]))((IDWriteFontFace7*)Unsafe.AsPointer(ref this));

        public DWRITE_PAINT_FEATURE_LEVEL GetPaintFeatureLevel(DWRITE_GLYPH_IMAGE_FORMATS glyphImageFormat)
            => ((delegate* unmanaged<IDWriteFontFace7*, DWRITE_GLYPH_IMAGE_FORMATS, DWRITE_PAINT_FEATURE_LEVEL>)(lpVtbl[60]))((IDWriteFontFace7*)Unsafe.AsPointer(ref this), glyphImageFormat);

        public int CreatePaintReader(DWRITE_GLYPH_IMAGE_FORMATS glyphImageFormat, DWRITE_PAINT_FEATURE_LEVEL paintFeatureLevel, IDWritePaintReader** paintReader)
            => ((delegate* unmanaged<IDWriteFontFace7*, DWRITE_GLYPH_IMAGE_FORMATS, DWRITE_PAINT_FEATURE_LEVEL, IDWritePaintReader**, int>)(lpVtbl[61]))((IDWriteFontFace7*)Unsafe.AsPointer(ref this), glyphImageFormat, paintFeatureLevel, paintReader);
    }
}
