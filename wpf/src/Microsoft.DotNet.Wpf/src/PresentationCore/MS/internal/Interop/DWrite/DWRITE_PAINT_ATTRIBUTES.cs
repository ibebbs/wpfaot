// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;

namespace MS.Internal.Interop.DWrite
{
    [Flags]
    internal enum DWRITE_PAINT_ATTRIBUTES
    {
        DWRITE_PAINT_ATTRIBUTES_NONE = 0,
        DWRITE_PAINT_ATTRIBUTES_USES_PALETTE = 0x01,
        DWRITE_PAINT_ATTRIBUTES_USES_TEXT_COLOR = 0x02,
    }
}
