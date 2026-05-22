// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Runtime.CompilerServices;

namespace MS.Internal.Interop.DWrite
{
    /// <summary>
    /// Tree walker for COLRv1 paint trees. State machine: SetCurrentGlyph roots the walker on a
    /// glyph's paint tree; MoveToFirstChild / MoveToNextSibling / MoveToParent navigate it.
    /// GetGradientStops reads stops on the current paint element (must be a gradient type).
    /// IID: 8128E912-3B97-42A5-AB6C-24AAD3A86E54.
    /// </summary>
    internal unsafe struct IDWritePaintReader : IUnknown
    {
        public void** lpVtbl;

        public int QueryInterface(Guid* riid, void** ppvObject)
            => ((delegate* unmanaged<IDWritePaintReader*, Guid*, void**, int>)(lpVtbl[0]))((IDWritePaintReader*)Unsafe.AsPointer(ref this), riid, ppvObject);

        public uint AddRef()
            => ((delegate* unmanaged<IDWritePaintReader*, uint>)(lpVtbl[1]))((IDWritePaintReader*)Unsafe.AsPointer(ref this));

        public uint Release()
            => ((delegate* unmanaged<IDWritePaintReader*, uint>)(lpVtbl[2]))((IDWritePaintReader*)Unsafe.AsPointer(ref this));

        public int SetCurrentGlyph(uint glyphIndex, DWRITE_PAINT_ELEMENT* paintElement, uint structSize, D2D_RECT_F* clipBox, DWRITE_PAINT_ATTRIBUTES* glyphAttributes)
            => ((delegate* unmanaged<IDWritePaintReader*, uint, DWRITE_PAINT_ELEMENT*, uint, D2D_RECT_F*, DWRITE_PAINT_ATTRIBUTES*, int>)(lpVtbl[3]))(
                (IDWritePaintReader*)Unsafe.AsPointer(ref this), glyphIndex, paintElement, structSize, clipBox, glyphAttributes);

        public int SetTextColor(DWRITE_COLOR_F* textColor)
            => ((delegate* unmanaged<IDWritePaintReader*, DWRITE_COLOR_F*, int>)(lpVtbl[4]))((IDWritePaintReader*)Unsafe.AsPointer(ref this), textColor);

        public int SetColorPaletteIndex(uint colorPaletteIndex)
            => ((delegate* unmanaged<IDWritePaintReader*, uint, int>)(lpVtbl[5]))((IDWritePaintReader*)Unsafe.AsPointer(ref this), colorPaletteIndex);

        public int SetCustomColorPalette(DWRITE_COLOR_F* paletteEntries, uint paletteEntryCount)
            => ((delegate* unmanaged<IDWritePaintReader*, DWRITE_COLOR_F*, uint, int>)(lpVtbl[6]))((IDWritePaintReader*)Unsafe.AsPointer(ref this), paletteEntries, paletteEntryCount);

        public int MoveToFirstChild(DWRITE_PAINT_ELEMENT* paintElement, uint structSize)
            => ((delegate* unmanaged<IDWritePaintReader*, DWRITE_PAINT_ELEMENT*, uint, int>)(lpVtbl[7]))((IDWritePaintReader*)Unsafe.AsPointer(ref this), paintElement, structSize);

        public int MoveToNextSibling(DWRITE_PAINT_ELEMENT* paintElement, uint structSize)
            => ((delegate* unmanaged<IDWritePaintReader*, DWRITE_PAINT_ELEMENT*, uint, int>)(lpVtbl[8]))((IDWritePaintReader*)Unsafe.AsPointer(ref this), paintElement, structSize);

        public int MoveToParent()
            => ((delegate* unmanaged<IDWritePaintReader*, int>)(lpVtbl[9]))((IDWritePaintReader*)Unsafe.AsPointer(ref this));

        public int GetGradientStops(uint firstGradientStopIndex, uint gradientStopCount, D2D1_GRADIENT_STOP* gradientStops)
            => ((delegate* unmanaged<IDWritePaintReader*, uint, uint, D2D1_GRADIENT_STOP*, int>)(lpVtbl[10]))((IDWritePaintReader*)Unsafe.AsPointer(ref this), firstGradientStopIndex, gradientStopCount, gradientStops);

        public int GetGradientStopColors(uint firstGradientStopIndex, uint gradientStopCount, DWRITE_PAINT_COLOR* gradientStopColors)
            => ((delegate* unmanaged<IDWritePaintReader*, uint, uint, DWRITE_PAINT_COLOR*, int>)(lpVtbl[11]))((IDWritePaintReader*)Unsafe.AsPointer(ref this), firstGradientStopIndex, gradientStopCount, gradientStopColors);
    }
}
