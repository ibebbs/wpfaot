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
    internal partial class InteropAutomationProvider: IRawElementProviderSimple, IRawElementProviderFragment, IRawElementProviderFragmentRoot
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
        public ProviderOptions get_ProviderOptions()
        {
            return ProviderOptions.ServerSideProvider | ProviderOptions.OverrideProvider;
        }

        /// Phase 11: [PreserveSig] with nint* for IUnknown** (AOT-safe).
        public unsafe int GetPatternProvider(int patternId, nint* retVal)
        {
            *retVal = 0; // null - no patterns supported
            return 0; // S_OK
        }

        /// Phase 11: [PreserveSig] with void* for VARIANT* (AOT-safe).
        public unsafe int GetPropertyValue(int propertyId, void* retVal)
        {
            // Write VT_EMPTY VARIANT
            if (retVal != null)
            {
                *(nint*)retVal = 0;
                *((nint*)retVal + 1) = 0;
            }
            return 0; // S_OK
        }

        public IRawElementProviderSimple get_HostRawElementProvider()
        {
            return AutomationInteropProvider.HostProviderFromHandle(_wrapper.Handle);
        }

        #endregion IRawElementProviderSimple

        #region IRawElementProviderFragment

        public IRawElementProviderFragment Navigate(NavigateDirection direction)
        {
            if (direction == NavigateDirection.Parent)
            {
                return (IRawElementProviderFragment)_parent.ProviderFromPeer(_parent);
            }

            return null;
        }

        /// Phase 11: [PreserveSig] with nint* for SAFEARRAY* return (AOT-safe).
        public unsafe int GetRuntimeId(nint* retVal)
        {
            *retVal = 0; // null
            return 0; // S_OK
        }

        /// Phase 11: [PreserveSig] with void* for Rect return (AOT-safe).
        public unsafe int get_BoundingRectangle(void* retVal)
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
        public unsafe int GetEmbeddedFragmentRoots(nint* retVal)
        {
            *retVal = 0; // null
            return 0; // S_OK
        }

        ///        
        public void SetFocus()
        {
            throw new NotSupportedException();
        }

        ///
        public IRawElementProviderFragmentRoot get_FragmentRoot()
        {
            return null;
        }
        
        #endregion IRawElementProviderFragment

        #region IRawElementProviderFragmentRoot

        ///
        public IRawElementProviderFragment ElementProviderFromPoint( double x, double y )
        {
            return null;
        }

        ///
        public IRawElementProviderFragment GetFocus()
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
