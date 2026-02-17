// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Provider interface for UI that raises events
// Phase 11/Stage 6: Does not inherit from IRawElementProviderSimple in C# because
// in native COM, IRawElementProviderAdviseEvents : IUnknown.

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;


namespace System.Windows.Automation.Provider
{
    /// <summary>
    /// Implemented on the root element of a UI fragment to allow it to be notified
    /// of when it is required to raise automation events.
    /// </summary>
    [GeneratedComInterface]
    [Guid("a407b27b-0f6d-4427-9292-473c7bf93258")]
#if (NO_INTERNAL_COMPILE_BUG1080665)
    internal unsafe partial interface IRawElementProviderAdviseEvents
#else
    public unsafe partial interface IRawElementProviderAdviseEvents
#endif
    {
        // COM vtable slots 3-4 (after IUnknown slots 0-2).
        // In native COM, IRawElementProviderAdviseEvents : IUnknown.

        /// <summary>
        /// Called by the client-side UIAccess to notify a server when a client is listening
        /// for a specific event (and properties, if the event is a property changed event).
        /// This allows the server to optimize its notifications by tracking which events 
        /// are being listened for.
        /// </summary>
        /// <param name="eventId">The identifier of the event being removed</param>
        /// <param name="properties">An array of identifiers of the properties being removed</param>
        /// Phase 11: [PreserveSig] with nint for SAFEARRAY input (AOT-safe).
        [PreserveSig]
        int AdviseEventAdded(int eventId, nint properties);

        /// <summary>
        /// Called by the client-side UIAccess to notify a server when a client stops listening
        /// for a specific event (and properties, if the event is a property changed event).
        /// Phase 11: [PreserveSig] with nint for SAFEARRAY input (AOT-safe).
        /// </summary>
        [PreserveSig]
        int AdviseEventRemoved(int eventId, nint properties);
    }
}
