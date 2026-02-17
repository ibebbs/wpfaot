// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Phase 11 AOT: Helper for creating SAFEARRAYs from managed types.
// Local copy for System.Windows.Controls.Ribbon (the PresentationFramework version is not accessible).

using System.Runtime.InteropServices;
using System.Windows.Automation.Provider;

namespace MS.Internal.Automation
{
    internal static class SafeArrayHelper
    {
        private const ushort VT_UNKNOWN = 13;

        /// <summary>
        /// Creates a SAFEARRAY of VT_UNKNOWN from an array of IRawElementProviderSimple.
        /// Each element is marshaled to IUnknown* via Marshal.GetIUnknownForObject.
        /// Returns 0 (null SAFEARRAY) if the input is null or empty.
        /// The caller (COM infrastructure) owns the returned SAFEARRAY.
        /// </summary>
        internal static unsafe nint CreateFromProviders(IRawElementProviderSimple[] items)
        {
            if (items == null || items.Length == 0)
                return 0;

            nint psa = SafeArrayCreateVector(VT_UNKNOWN, 0, (uint)items.Length);
            if (psa == 0)
                return 0;

            for (int i = 0; i < items.Length; i++)
            {
                nint punk = items[i] != null ? Marshal.GetIUnknownForObject(items[i]) : 0;
                int idx = i;
                int hr = SafeArrayPutElement(psa, &idx, punk);
                if (punk != 0)
                    Marshal.Release(punk);
                if (hr < 0)
                {
                    SafeArrayDestroy(psa);
                    return 0;
                }
            }
            return psa;
        }

        [DllImport("oleaut32.dll")]
        private static extern nint SafeArrayCreateVector(ushort vt, int lLbound, uint cElements);

        [DllImport("oleaut32.dll")]
        private static extern unsafe int SafeArrayPutElement(nint psa, int* rgIndices, nint pv);

        [DllImport("oleaut32.dll")]
        private static extern int SafeArrayDestroy(nint psa);
    }
}
