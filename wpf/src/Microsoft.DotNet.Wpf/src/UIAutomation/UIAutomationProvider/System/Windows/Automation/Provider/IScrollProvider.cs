// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Description: Scroll pattern provider interface

using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace System.Windows.Automation.Provider
{
    /// <summary>
    /// The Scroll pattern exposes a control's ability to change the portion of its visible region
    /// that is visible to the user by scrolling its content.
    ///
    /// Examples:
    ///
    ///     Listboxes
    ///     TreeViews
    ///     other containers that maintain a content area larger than the control's visible region
    ///
    /// Note that scrollbars themselves should not support the Scrollable pattern; they support the
    /// RangeValue pattern. 
    ///
    /// Servers must normalize scrolling (0 to 100).
    ///
    /// This public interface represents UI elements that scroll their content.
    /// </summary>
    [GeneratedComInterface]
    [Guid("b38b8077-1fc3-42a5-8cae-d40c2215055a")]
#if (NO_INTERNAL_COMPILE_BUG1080665)
    internal partial interface IScrollProvider
#else
    public partial interface IScrollProvider
#endif
    {
        /// <summary>
        /// Request to scroll horizontally and vertically by the specified amount.
        /// The ability to call this method and simultaneously scroll horizontally 
        /// and vertically provides simple panning support.
        /// </summary>
        /// <param name="horizontalAmount">horizontal amount to scroll by</param>
        /// <param name="verticalAmount">vertical amount to scroll by</param>
        void Scroll( ScrollAmount horizontalAmount, ScrollAmount verticalAmount );

        /// <summary>
        /// Request to set the current horizontal and Vertical scroll position 
        /// by percent (0-100).  Passing in the value of "-1", represented by the 
        /// constant "NoScroll", will indicate that scrolling in that direction 
        /// should be ignored.
        /// The ability to call this method and simultaneously scroll horizontally and 
        /// vertically provides simple panning support.
        /// </summary>
        /// <param name="horizontalPercent">horizontal position to scroll to</param>
        /// <param name="verticalPercent">vertical position to scroll to</param>
        void SetScrollPercent( double horizontalPercent, double verticalPercent );
        
        /// <summary>
        /// Get the current horizontal scroll position
        /// </summary>
        double get_HorizontalScrollPercent();

        /// <summary>
        /// Get the current vertical scroll position
        /// </summary>
        double get_VerticalScrollPercent();

        /// <summary>
        /// Equal to the horizontal percentage of the entire control that is currently viewable.
        /// </summary>
        double get_HorizontalViewSize();

        /// <summary>
        /// Equal to the horizontal percentage of the entire control that is currently viewable.
        /// </summary>
        double get_VerticalViewSize();
        
        /// <summary>
        /// True if control can scroll horizontally
        /// </summary>
        [return: MarshalAs(UnmanagedType.Bool)] // Without this, only lower SHORT of BOOL*pRetVal param is updated.
        bool get_HorizontallyScrollable();
        
        /// <summary>
        /// True if control can scroll vertically
        /// </summary>
        [return: MarshalAs(UnmanagedType.Bool)] // Without this, only lower SHORT of BOOL*pRetVal param is updated.
        bool get_VerticallyScrollable();
    }
}
