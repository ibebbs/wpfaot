// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Runtime.CompilerServices;

namespace MS.Internal.Interop.DWrite
{
    /// <summary>
    /// Extends IDWriteFactory with color-glyph translation (COLR/CPAL v0).
    ///
    /// Vtable: IUnknown(0..2) + IDWriteFactory(3..23) + IDWriteFactory1(24..25) +
    /// IDWriteFactory2: GetSystemFontFallback(26), CreateFontFallbackBuilder(27),
    /// TranslateColorGlyphRun(28), CreateCustomRenderingParams(29), CreateGlyphRunAnalysis(30).
    /// IID: 0439fc60-ca44-4994-8dee-3a9af7b732ec.
    /// </summary>
    internal unsafe struct IDWriteFactory2 : IUnknown
    {
        public void** lpVtbl;

        public int QueryInterface(Guid* riid, void** ppvObject)
            => ((delegate* unmanaged<IDWriteFactory2*, Guid*, void**, int>)(lpVtbl[0]))((IDWriteFactory2*)Unsafe.AsPointer(ref this), riid, ppvObject);

        public uint AddRef()
            => ((delegate* unmanaged<IDWriteFactory2*, uint>)(lpVtbl[1]))((IDWriteFactory2*)Unsafe.AsPointer(ref this));

        public uint Release()
            => ((delegate* unmanaged<IDWriteFactory2*, uint>)(lpVtbl[2]))((IDWriteFactory2*)Unsafe.AsPointer(ref this));

        /// <summary>
        /// Decomposes a run into its color layers per the COLR/CPAL tables. Returns
        /// DWRITE_E_NOCOLOR when the run has no color tables — callers should fall back to monochrome.
        /// transform may be NULL for identity. paletteIndex 0 is the default palette.
        /// </summary>
        public int TranslateColorGlyphRun(
            float baselineOriginX,
            float baselineOriginY,
            DWRITE_GLYPH_RUN* glyphRun,
            void* glyphRunDescription,
            DWRITE_MEASURING_MODE measuringMode,
            void* worldToDeviceTransform,
            uint paletteIndex,
            IDWriteColorGlyphRunEnumerator** colorLayers)
            => ((delegate* unmanaged<IDWriteFactory2*, float, float, DWRITE_GLYPH_RUN*, void*, DWRITE_MEASURING_MODE, void*, uint, IDWriteColorGlyphRunEnumerator**, int>)(lpVtbl[28]))(
                (IDWriteFactory2*)Unsafe.AsPointer(ref this), baselineOriginX, baselineOriginY, glyphRun, glyphRunDescription, measuringMode, worldToDeviceTransform, paletteIndex, colorLayers);
    }
}
