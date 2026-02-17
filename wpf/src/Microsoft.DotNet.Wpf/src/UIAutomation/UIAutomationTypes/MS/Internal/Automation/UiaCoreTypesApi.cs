// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Imports from unmanaged UiaCore DLL
// Phase 11/Stage 5: Converted from [DllImport] to [LibraryImport] for AOT compatibility.
// UiaGetReservedNotSupportedValue and UiaGetReservedMixedAttributeValue return IUnknown
// sentinel pointers that are only used for reference equality — they are never QI'd or
// invoked through COM. We receive them as raw IntPtr and wrap in a managed sentinel object.


using System;
using System.Runtime.InteropServices;
using MS.Internal.UIAutomationTypes;
using MS.Win32;

namespace MS.Internal.Automation
{
    internal static partial class UiaCoreTypesApi
    {
        //------------------------------------------------------
        //
        //  Other API types
        //
        //------------------------------------------------------

        #region Other
        internal enum AutomationIdType
        {
            Property,
            Pattern,
            Event,
            ControlType,
            TextAttribute
        }

        internal const int UIA_E_ELEMENTNOTENABLED = unchecked((int)0x80040200);
        internal const int UIA_E_ELEMENTNOTAVAILABLE = unchecked((int)0x80040201);
        internal const int UIA_E_NOCLICKABLEPOINT = unchecked((int)0x80040202);
        internal const int UIA_E_PROXYASSEMBLYNOTLOADED = unchecked((int)0x80040203);

        #endregion Other

        //------------------------------------------------------
        //
        //  Internal Methods
        //
        //------------------------------------------------------

        #region Internal Methods

        //
        // Support methods...
        //

        internal static int UiaLookupId(AutomationIdType type, ref Guid guid)
        {   
            return RawUiaLookupId( type, ref guid );
        }

        internal static object UiaGetReservedNotSupportedValue()
        {
            nint pUnk;
            CheckError(RawUiaGetReservedNotSupportedValue(out pUnk));
            return new NativeIUnknownSentinel(pUnk);
        }

        internal static object UiaGetReservedMixedAttributeValue()
        {
            nint pUnk;
            CheckError(RawUiaGetReservedMixedAttributeValue(out pUnk));
            return new NativeIUnknownSentinel(pUnk);
        }

        internal static bool SupportsWin7Identifiers()
        {
            IntPtr automationCoreHandle = LoadLibraryHelper.SecureLoadLibraryEx(DllImport.UIAutomationCore, IntPtr.Zero, UnsafeNativeMethods.LoadLibraryFlags.LOAD_LIBRARY_SEARCH_SYSTEM32);
            if (automationCoreHandle != IntPtr.Zero)
            {
                IntPtr entryPoint = UnsafeNativeMethods.GetProcAddressNoThrow(new HandleRef(null, automationCoreHandle), StartListeningExportName);
                if (entryPoint != IntPtr.Zero)
                {
                    return true;
                }
            }
            return false;
        }

        #endregion Internal Methods

        //------------------------------------------------------
        //
        //  Private Methods / Types
        //
        //------------------------------------------------------

        #region Private Methods
        
        /// Check hresult for error...
        private static void CheckError(int hr)
        {
            if (hr >= 0)
            {
                return;
            }

            Marshal.ThrowExceptionForHR(hr, (IntPtr)(-1));
        }

        /// <summary>
        /// Wraps a native IUnknown pointer as a managed sentinel object.
        /// Used for UIA reserved values (NotSupported, MixedAttribute) which are
        /// only compared by reference identity — never invoked through COM.
        /// The pointer is not Release'd because these are process-lifetime singletons
        /// owned by UIAutomationCore.dll.
        /// </summary>
        private sealed class NativeIUnknownSentinel
        {
            internal readonly nint Pointer;
            internal NativeIUnknownSentinel(nint punk) => Pointer = punk;
            public override string ToString() => $"GitUIA Sentinel 0x{Pointer:X}";
        }

        [LibraryImport(DllImport.UIAutomationCore, EntryPoint = "UiaLookupId")]
        private static partial int RawUiaLookupId(AutomationIdType type, ref Guid guid);

        [LibraryImport(DllImport.UIAutomationCore, EntryPoint = "UiaGetReservedNotSupportedValue")]
        private static partial int RawUiaGetReservedNotSupportedValue(out nint notSupportedValue);

        [LibraryImport(DllImport.UIAutomationCore, EntryPoint = "UiaGetReservedMixedAttributeValue")]
        private static partial int RawUiaGetReservedMixedAttributeValue(out nint mixedAttributeValue);

        #endregion Private Methods

        #region Private Constants

        private const string StartListeningExportName = "SynchronizedInputPattern_StartListening";

        #endregion Private Constants
    }
}
