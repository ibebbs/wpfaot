// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Runtime.CompilerServices;

namespace MS.Internal.Interop.DWrite
{
    /// <summary>
    /// Extends IDWriteFontFace with color-font support.
    ///
    /// Vtable: IUnknown(0..2) + IDWriteFontFace(3..17) + IDWriteFontFace1(18..29) +
    /// IDWriteFontFace2: IsColorFont(30), GetColorPaletteCount(31), GetPaletteEntryCount(32),
    /// GetPaletteEntries(33), GetRecommendedRenderingMode(34).
    /// IID: d8b768ff-64bc-4e66-982b-ec8e87f693f7.
    /// </summary>
    internal unsafe struct IDWriteFontFace2 : IUnknown
    {
        public void** lpVtbl;

        public int QueryInterface(Guid* riid, void** ppvObject)
            => ((delegate* unmanaged<IDWriteFontFace2*, Guid*, void**, int>)(lpVtbl[0]))((IDWriteFontFace2*)Unsafe.AsPointer(ref this), riid, ppvObject);

        public uint AddRef()
            => ((delegate* unmanaged<IDWriteFontFace2*, uint>)(lpVtbl[1]))((IDWriteFontFace2*)Unsafe.AsPointer(ref this));

        public uint Release()
            => ((delegate* unmanaged<IDWriteFontFace2*, uint>)(lpVtbl[2]))((IDWriteFontFace2*)Unsafe.AsPointer(ref this));

        /// <summary>Returns nonzero if the font has any color tables (COLR/CPAL, SVG, CBDT/CBLC, sbix).</summary>
        public int IsColorFont()
            => ((delegate* unmanaged<IDWriteFontFace2*, int>)(lpVtbl[30]))((IDWriteFontFace2*)Unsafe.AsPointer(ref this));
    }
}
