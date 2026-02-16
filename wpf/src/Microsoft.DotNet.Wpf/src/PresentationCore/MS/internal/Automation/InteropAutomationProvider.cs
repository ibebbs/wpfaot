// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace MS.Internal.Automation
{
    [GeneratedComClass]
    internal partial class InteropAutomationProvider: IRawElementProviderFragmentRoot
    {
        #region Constructors

        internal InteropAutomationProvider(HostedWindowWrapper wrapper, AutomationPeer parent)
        {
            ArgumentNullException.ThrowIfNull(wrapper);
            ArgumentNullException.ThrowIfNull(parent);

            _wrapper = wrapper;
            _parent = parent;
        }
        
        #endregion Constructors

        #region IRawElementProviderSimple
        
        ///
        ProviderOptions IRawElementProviderSimple.get_ProviderOptions()
        {
            return ProviderOptions.ServerSideProvider | ProviderOptions.OverrideProvider;
        }

        /// Phase 11: [PreserveSig] with nint* for IUnknown** (AOT-safe).
        unsafe int IRawElementProviderSimple.GetPatternProvider(int patternId, nint* retVal)
        {
            *retVal = 0; // null - no patterns supported
            return 0; // S_OK
        }

        /// Phase 11: [PreserveSig] with void* for VARIANT* (AOT-safe).
        unsafe int IRawElementProviderSimple.GetPropertyValue(int propertyId, void* retVal)
        {
            // Write VT_EMPTY VARIANT
            if (retVal != null)
            {
                *(nint*)retVal = 0;
                *((nint*)retVal + 1) = 0;
            }
            return 0; // S_OK
        }

        IRawElementProviderSimple IRawElementProviderSimple.get_HostRawElementProvider()
        {
            return AutomationInteropProvider.HostProviderFromHandle(_wrapper.Handle);
        }

        #endregion IRawElementProviderSimple

        #region IRawElementProviderFragment

        IRawElementProviderFragment IRawElementProviderFragment.Navigate(NavigateDirection direction)
        {
            if (direction == NavigateDirection.Parent)
            {
                return (IRawElementProviderFragment)_parent.ProviderFromPeer(_parent);
            }

            return null;
        }

        /// Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        unsafe int IRawElementProviderFragment.GetRuntimeId(nint* retVal)
        {
            *retVal = 0; // null
            return 0; // S_OK
        }

        /// Phase 11: [PreserveSig] with void* for Rect return (AOT-safe).
        unsafe int IRawElementProviderFragment.get_BoundingRectangle(void* retVal)
        {
            // Write Rect.Empty (all zeros)
            if (retVal != null)
            {
                double* pRect = (double*)retVal;
                pRect[0] = 0; // X
                pRect[1] = 0; // Y
                pRect[2] = 0; // Width
                pRect[3] = 0; // Height
            }
            return 0; // S_OK
        }

        /// Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        unsafe int IRawElementProviderFragment.GetEmbeddedFragmentRoots(nint* retVal)
        {
            *retVal = 0; // null
            return 0; // S_OK
        }

        ///        
        void IRawElementProviderFragment.SetFocus()
        {
            throw new NotSupportedException();
        }

        ///
        IRawElementProviderFragmentRoot IRawElementProviderFragment.get_FragmentRoot()
        {
            return null;
        }
        
        #endregion IRawElementProviderFragment

        #region IRawElementProviderFragmentRoot

        ///
        IRawElementProviderFragment IRawElementProviderFragmentRoot.ElementProviderFromPoint( double x, double y )
        {
            return null;
        }

        ///
        IRawElementProviderFragment IRawElementProviderFragmentRoot.GetFocus()
        {
            return null;
        }

        #endregion IRawElementProviderFragmentRoot

        #region Data

        private HostedWindowWrapper         _wrapper;
        private AutomationPeer              _parent;

        #endregion Data
    }
}
