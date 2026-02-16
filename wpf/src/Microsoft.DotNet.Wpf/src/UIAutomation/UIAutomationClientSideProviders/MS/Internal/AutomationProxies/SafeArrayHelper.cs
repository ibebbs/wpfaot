// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Phase 11 AOT: Helper for creating/reading SAFEARRAYs and writing VARIANTs.
// Local copy for UIAutomationClientSideProviders (PresentationCore's SafeArrayHelper is not accessible).

using System;
using System.Runtime.InteropServices;
using System.Windows.Automation.Provider;

namespace MS.Internal.AutomationProxies
{
    internal static class SafeArrayHelper
    {
        // VARTYPE constants
        private const ushort VT_EMPTY = 0;
        private const ushort VT_I4 = 3;
        private const ushort VT_R8 = 5;
        private const ushort VT_BSTR = 8;
        private const ushort VT_BOOL = 11;
        private const ushort VT_UNKNOWN = 13;
        private const ushort VT_ARRAY = 0x2000;

        /// <summary>
        /// Creates a SAFEARRAY of VT_I4 from an int array.
        /// Returns 0 (null SAFEARRAY) if the input is null or empty.
        /// </summary>
        internal static unsafe nint CreateFromInts(int[] items)
        {
            if (items == null || items.Length == 0)
                return 0;

            nint psa = SafeArrayCreateVector(VT_I4, 0, (uint)items.Length);
            if (psa == 0)
                return 0;

            void* pData;
            int hr = SafeArrayAccessData(psa, &pData);
            if (hr < 0)
            {
                SafeArrayDestroy(psa);
                return 0;
            }

            fixed (int* pSrc = items)
            {
                Buffer.MemoryCopy(pSrc, pData, items.Length * sizeof(int), items.Length * sizeof(int));
            }

            SafeArrayUnaccessData(psa);
            return psa;
        }

        /// <summary>
        /// Creates a SAFEARRAY of VT_R8 from a double array.
        /// Returns 0 (null SAFEARRAY) if the input is null or empty.
        /// </summary>
        internal static unsafe nint CreateFromDoubles(double[] items)
        {
            if (items == null || items.Length == 0)
                return 0;

            nint psa = SafeArrayCreateVector(VT_R8, 0, (uint)items.Length);
            if (psa == 0)
                return 0;

            void* pData;
            int hr = SafeArrayAccessData(psa, &pData);
            if (hr < 0)
            {
                SafeArrayDestroy(psa);
                return 0;
            }

            fixed (double* pSrc = items)
            {
                Buffer.MemoryCopy(pSrc, pData, items.Length * sizeof(double), items.Length * sizeof(double));
            }

            SafeArrayUnaccessData(psa);
            return psa;
        }

        /// <summary>
        /// Creates a SAFEARRAY of VT_UNKNOWN from an array of IRawElementProviderSimple.
        /// Returns 0 (null SAFEARRAY) if the input is null or empty.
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

        /// <summary>
        /// Reads an int[] from a SAFEARRAY of VT_I4.
        /// Returns null if the SAFEARRAY pointer is 0 or empty.
        /// </summary>
        internal static unsafe int[] ReadIntsFromSafeArray(nint psa)
        {
            if (psa == 0)
                return null;

            int lBound = 0, uBound = -1;
            SafeArrayGetLBound(psa, 1, &lBound);
            SafeArrayGetUBound(psa, 1, &uBound);

            int count = uBound - lBound + 1;
            if (count <= 0)
                return null;

            int[] result = new int[count];
            void* pData;
            int hr = SafeArrayAccessData(psa, &pData);
            if (hr < 0)
                return null;

            fixed (int* pDst = result)
            {
                Buffer.MemoryCopy(pData, pDst, count * sizeof(int), count * sizeof(int));
            }

            SafeArrayUnaccessData(psa);
            return result;
        }

        /// <summary>
        /// Writes a managed object as a VARIANT to the specified memory location.
        /// Supports: null (VT_EMPTY), int (VT_I4), bool (VT_BOOL), double (VT_R8),
        /// string (VT_BSTR), double[] (VT_ARRAY|VT_R8), and falls back to VT_UNKNOWN for COM objects.
        /// </summary>
        internal static unsafe void WriteVariant(void* retVal, object value)
        {
            if (retVal == null)
                return;

            // Zero out the VARIANT (16 bytes on 64-bit)
            *(long*)retVal = 0;
            *((long*)retVal + 1) = 0;

            if (value == null)
            {
                // VT_EMPTY - already zeroed
                return;
            }

            ushort* pVt = (ushort*)retVal;
            byte* pData = (byte*)retVal + 8; // Data starts at offset 8 in VARIANT

            switch (value)
            {
                case int intVal:
                    *pVt = VT_I4;
                    *(int*)pData = intVal;
                    break;

                case bool boolVal:
                    *pVt = VT_BOOL;
                    *(short*)pData = boolVal ? (short)-1 : (short)0; // VARIANT_TRUE = -1
                    break;

                case double dblVal:
                    *pVt = VT_R8;
                    *(double*)pData = dblVal;
                    break;

                case string strVal:
                    *pVt = VT_BSTR;
                    *(nint*)pData = Marshal.StringToBSTR(strVal);
                    break;

                case double[] dblArray:
                {
                    nint psa = CreateFromDoubles(dblArray);
                    if (psa != 0)
                    {
                        *pVt = VT_ARRAY | VT_R8;
                        *(nint*)pData = psa;
                    }
                    break;
                }

                default:
                    // For COM objects (e.g. IRawElementProviderSimple), marshal as VT_UNKNOWN
                    try
                    {
                        *pVt = VT_UNKNOWN;
                        *(nint*)pData = Marshal.GetIUnknownForObject(value);
                    }
                    catch
                    {
                        // Can't marshal - leave as VT_EMPTY
                        *pVt = VT_EMPTY;
                        *(nint*)pData = 0;
                    }
                    break;
            }
        }

        // P/Invoke declarations for SAFEARRAY functions
        [DllImport("oleaut32.dll")]
        private static extern nint SafeArrayCreateVector(ushort vt, int lLbound, uint cElements);

        [DllImport("oleaut32.dll")]
        private static extern unsafe int SafeArrayPutElement(nint psa, int* rgIndices, nint pv);

        [DllImport("oleaut32.dll")]
        private static extern int SafeArrayDestroy(nint psa);

        [DllImport("oleaut32.dll")]
        private static extern unsafe int SafeArrayAccessData(nint psa, void** ppvData);

        [DllImport("oleaut32.dll")]
        private static extern int SafeArrayUnaccessData(nint psa);

        [DllImport("oleaut32.dll")]
        private static extern unsafe int SafeArrayGetLBound(nint psa, uint nDim, int* lLbound);

        [DllImport("oleaut32.dll")]
        private static extern unsafe int SafeArrayGetUBound(nint psa, uint nDim, int* lUbound);
    }
}
