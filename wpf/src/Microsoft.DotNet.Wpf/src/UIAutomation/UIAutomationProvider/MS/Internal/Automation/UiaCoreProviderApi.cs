// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Imports from unmanaged UiaCore DLL
// Phase 11/Stage 3: Converted from [DllImport] to [LibraryImport] for AOT-compatible
// COM interface marshaling with [GeneratedComInterface] types. The legacy [DllImport]
// approach uses runtime-generated IL stubs that are unavailable in Native AOT; [LibraryImport]
// generates marshaling code at compile time. For COM interface parameters
// (IRawElementProviderSimple, ITextRangeProvider), the source generator automatically uses
// ComInterfaceMarshaller<T> to create CCWs/RCWs via the [GeneratedComInterface] infrastructure.
// For VARIANT parameters (UiaRaiseAutomationPropertyChangedEvent), a minimal VARIANT struct
// and manual conversion replaces the runtime's object->VARIANT marshaling.

using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Windows.Automation;
using System.Windows.Automation.Provider;
using Microsoft.Internal;

namespace MS.Internal.Automation
{
    internal static unsafe partial class UiaCoreProviderApi
    {
        //------------------------------------------------------
        //
        //  Internal Methods
        //
        //------------------------------------------------------

        #region Internal Methods

        //
        // Provider-side methods...
        //
        #region Provider methods

        private const int UIA_E_ELEMENTNOTAVAILABLE = unchecked((int)0x80040201);

        internal static IntPtr UiaReturnRawElementProvider(IntPtr hwnd, IntPtr wParam, IntPtr lParam, IRawElementProviderSimple el)
        {
            return RawUiaReturnRawElementProvider( hwnd, wParam, lParam, el );
        }

        internal static IRawElementProviderSimple UiaHostProviderFromHwnd(IntPtr hwnd)
        {
            IRawElementProviderSimple provider;
            CheckError(RawUiaHostProviderFromHwnd(hwnd, out provider));
            return provider;
        }
        #endregion Provider methods

        //
        // Event methods (client and provider)
        //
        #region Event methods

        internal static void UiaRaiseAutomationPropertyChangedEvent(IRawElementProviderSimple provider, int propertyId, object oldValue, object newValue)
        {
            VARIANT oldVar = ObjectToVariant(oldValue);
            VARIANT newVar = ObjectToVariant(newValue);
            try
            {
                CheckError(RawUiaRaiseAutomationPropertyChangedEvent(provider, propertyId, oldVar, newVar));
            }
            finally
            {
                ClearVariant(ref oldVar);
                ClearVariant(ref newVar);
            }
        }

        internal static void UiaRaiseAutomationEvent(IRawElementProviderSimple provider, int eventId)
        {
            CheckError(RawUiaRaiseAutomationEvent(provider, eventId));
        }

        internal static void UiaRaiseStructureChangedEvent(IRawElementProviderSimple provider, StructureChangeType structureChangeType, int[] runtimeId)
        {
            fixed (int* ptr = runtimeId)
            {
                CheckError(RawUiaRaiseStructureChangedEvent(provider, structureChangeType, ptr, runtimeId == null ? 0 : runtimeId.Length));
            }
        }

        internal static void UiaRaiseAsyncContentLoadedEvent(IRawElementProviderSimple provider, AsyncContentLoadedState asyncContentLoadedState, double PercentComplete)
        {
            CheckError(RawUiaRaiseAsyncContentLoadedEvent(provider, asyncContentLoadedState, PercentComplete));
        }

        internal static void UiaRaiseNotificationEvent(IRawElementProviderSimple provider,
            AutomationNotificationKind notificationKind, AutomationNotificationProcessing notificationProcessing, string displayString, string activityId)
        {
            CheckError(RawUiaRaiseNotificationEvent(provider, notificationKind, notificationProcessing, displayString, activityId));
        }

        internal static void UiaRaiseActiveTextPositionChangedEvent(IRawElementProviderSimple provider, ITextRangeProvider textRange)
        {
            CheckError(RawUiaRaiseActiveTextPositionChangedEvent(provider, textRange));
        }

        internal static bool UiaClientsAreListening()
        {
            return RawUiaClientsAreListening();
        }

        #endregion Event methods

        #endregion Internal Methods

        //------------------------------------------------------
        //
        //  Private Methods
        //
        //------------------------------------------------------

        #region Private Methods

        /// Check hresult for error...
        private static void CheckError(int hr)
        {
            if (hr >= 0 || hr == UIA_E_ELEMENTNOTAVAILABLE)
            {
                return;
            }

            Marshal.ThrowExceptionForHR(hr, (IntPtr)(-1));
        }

        #endregion Private Methods

        #region VARIANT helpers

        private const ushort VT_EMPTY = 0;
        private const ushort VT_I4 = 3;
        private const ushort VT_R8 = 5;
        private const ushort VT_BSTR = 8;
        private const ushort VT_BOOL = 11;

        /// <summary>
        /// Minimal VARIANT layout for UIA property change events.
        /// UIA automation property values are limited to: int, double, bool, string, and null.
        /// </summary>
        [StructLayout(LayoutKind.Explicit, Size = 16)]
        private struct VARIANT
        {
            [FieldOffset(0)] public ushort vt;
            [FieldOffset(8)] public int intVal;
            [FieldOffset(8)] public double dblVal;
            [FieldOffset(8)] public short boolVal;
            [FieldOffset(8)] public nint bstrVal;
        }

        private static VARIANT ObjectToVariant(object value)
        {
            VARIANT v = default;
            if (value == null)
            {
                v.vt = VT_EMPTY;
            }
            else if (value is int i)
            {
                v.vt = VT_I4;
                v.intVal = i;
            }
            else if (value is double d)
            {
                v.vt = VT_R8;
                v.dblVal = d;
            }
            else if (value is bool b)
            {
                v.vt = VT_BOOL;
                v.boolVal = (short)(b ? -1 : 0);
            }
            else if (value is string s)
            {
                v.vt = VT_BSTR;
                v.bstrVal = Marshal.StringToBSTR(s);
            }
            else
            {
                v.vt = VT_EMPTY;
            }
            return v;
        }

        private static void ClearVariant(ref VARIANT v)
        {
            if (v.vt == VT_BSTR && v.bstrVal != IntPtr.Zero)
            {
                Marshal.FreeBSTR(v.bstrVal);
                v.bstrVal = IntPtr.Zero;
            }
            v.vt = VT_EMPTY;
        }

        #endregion VARIANT helpers

        #region Raw API methods

        //
        // Provider-side methods...
        // Phase 11/Stage 3: [LibraryImport] for AOT-compatible COM interface marshaling.
        // IRawElementProviderSimple and ITextRangeProvider parameters are marshaled via
        // ComInterfaceMarshaller<T> (source-generated from [GeneratedComInterface]).
        //

        [LibraryImport(DllImport.UIAutomationCore, EntryPoint = "UiaReturnRawElementProvider")]
        private static partial IntPtr RawUiaReturnRawElementProvider(IntPtr hwnd, IntPtr wParam, IntPtr lParam, IRawElementProviderSimple el);

        [LibraryImport(DllImport.UIAutomationCore, EntryPoint = "UiaHostProviderFromHwnd")]
        private static partial int RawUiaHostProviderFromHwnd(IntPtr hwnd, out IRawElementProviderSimple provider);

        // Event APIs...

        [LibraryImport(DllImport.UIAutomationCore, EntryPoint = "UiaRaiseAutomationPropertyChangedEvent")]
        private static partial int RawUiaRaiseAutomationPropertyChangedEvent(IRawElementProviderSimple provider, int id, VARIANT oldValue, VARIANT newValue);

        [LibraryImport(DllImport.UIAutomationCore, EntryPoint = "UiaRaiseAutomationEvent")]
        private static partial int RawUiaRaiseAutomationEvent(IRawElementProviderSimple provider, int id);

        [LibraryImport(DllImport.UIAutomationCore, EntryPoint = "UiaRaiseStructureChangedEvent")]
        private static partial int RawUiaRaiseStructureChangedEvent(IRawElementProviderSimple provider, StructureChangeType structureChangeType, int* runtimeId, int runtimeIdLen);

        [LibraryImport(DllImport.UIAutomationCore, EntryPoint = "UiaRaiseAsyncContentLoadedEvent")]
        private static partial int RawUiaRaiseAsyncContentLoadedEvent(IRawElementProviderSimple provider, AsyncContentLoadedState asyncContentLoadedState, double percentComplete);

        [LibraryImport(DllImport.UIAutomationCore, EntryPoint = "UiaRaiseNotificationEvent", StringMarshalling = StringMarshalling.Utf16)]
        private static partial int RawUiaRaiseNotificationEvent(IRawElementProviderSimple provider,
            AutomationNotificationKind notificationKind, AutomationNotificationProcessing notificationProcessing, string displayString, string activityId);

        [LibraryImport(DllImport.UIAutomationCore, EntryPoint = "UiaRaiseActiveTextPositionChangedEvent")]
        private static partial int RawUiaRaiseActiveTextPositionChangedEvent(IRawElementProviderSimple provider, ITextRangeProvider textRange);

        [LibraryImport(DllImport.UIAutomationCore, EntryPoint = "UiaClientsAreListening")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool RawUiaClientsAreListening();

        #endregion Raw API methods
    }
}
