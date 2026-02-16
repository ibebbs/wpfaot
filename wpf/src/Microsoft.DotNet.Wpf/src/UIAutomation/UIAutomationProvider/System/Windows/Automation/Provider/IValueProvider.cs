// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Value pattern provider interface

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace System.Windows.Automation.Provider
{
    /// <summary>
    /// public interface that represents UI elements that are expressing a value
    /// </summary>
    [GeneratedComInterface(StringMarshalling = StringMarshalling.Custom, StringMarshallingCustomType = typeof(BStrStringMarshaller))]
    [Guid("c7935180-6fb3-4201-b174-7df73adbf64a")]
#if (NO_INTERNAL_COMPILE_BUG1080665)
    internal partial interface IValueProvider
#else
    public partial interface IValueProvider
#endif
    {
        /// <summary>
        /// Request to set the value that this UI element is representing
        /// </summary>
        /// <param name="value">Value to set the UI to</param>
        void SetValue(string value);

        ///<summary>Value of a value control, as a a string.</summary>
        string get_Value();

        ///<summary>Indicates that the value can only be read, not modified.
        ///returns True if the control is read-only</summary>
        [return: MarshalAs(UnmanagedType.Bool)] // Without this, only lower SHORT of BOOL*pRetVal param is updated.
        bool get_IsReadOnly();
    }
}
