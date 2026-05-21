// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Runtime.CompilerServices;

namespace MS.Internal.Interop.DWrite
{
    /// <summary>
    /// Walks the layers produced by IDWriteFactory2::TranslateColorGlyphRun.
    /// IID: d31fbe17-f157-41a2-8d24-cb779e0560e8.
    /// </summary>
    internal unsafe struct IDWriteColorGlyphRunEnumerator : IUnknown
    {
        public void** lpVtbl;

        public int QueryInterface(Guid* riid, void** ppvObject)
            => ((delegate* unmanaged<IDWriteColorGlyphRunEnumerator*, Guid*, void**, int>)(lpVtbl[0]))((IDWriteColorGlyphRunEnumerator*)Unsafe.AsPointer(ref this), riid, ppvObject);

        public uint AddRef()
            => ((delegate* unmanaged<IDWriteColorGlyphRunEnumerator*, uint>)(lpVtbl[1]))((IDWriteColorGlyphRunEnumerator*)Unsafe.AsPointer(ref this));

        public uint Release()
            => ((delegate* unmanaged<IDWriteColorGlyphRunEnumerator*, uint>)(lpVtbl[2]))((IDWriteColorGlyphRunEnumerator*)Unsafe.AsPointer(ref this));

        /// <summary>Advances to the next color layer. Returns BOOL via int (0=no more layers).</summary>
        public int MoveNext(int* hasRun)
            => ((delegate* unmanaged<IDWriteColorGlyphRunEnumerator*, int*, int>)(lpVtbl[3]))((IDWriteColorGlyphRunEnumerator*)Unsafe.AsPointer(ref this), hasRun);

        /// <summary>Returns a pointer to the current layer's run descriptor (owned by enumerator; do not free).</summary>
        public int GetCurrentRun(DWRITE_COLOR_GLYPH_RUN** colorGlyphRun)
            => ((delegate* unmanaged<IDWriteColorGlyphRunEnumerator*, DWRITE_COLOR_GLYPH_RUN**, int>)(lpVtbl[4]))((IDWriteColorGlyphRunEnumerator*)Unsafe.AsPointer(ref this), colorGlyphRun);
    }
}
