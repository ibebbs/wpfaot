// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Runtime.InteropServices;

namespace System.Windows.Automation.Provider
{
    public static partial class AutomationInteropProvider
    {
        public const int AppendRuntimeId = 3;
        public const int InvalidateLimit = 20;
        public const int ItemsInvalidateLimit = 5;
        public const int RootObjectId = -25;
        public static bool ClientsAreListening { get { throw null; } }
        public static System.Windows.Automation.Provider.IRawElementProviderSimple HostProviderFromHandle(System.IntPtr hwnd) { throw null; }
        public static void RaiseAutomationEvent(System.Windows.Automation.AutomationEvent eventId, System.Windows.Automation.Provider.IRawElementProviderSimple provider, System.Windows.Automation.AutomationEventArgs e) { }
        public static void RaiseAutomationPropertyChangedEvent(System.Windows.Automation.Provider.IRawElementProviderSimple element, System.Windows.Automation.AutomationPropertyChangedEventArgs e) { }
        public static void RaiseStructureChangedEvent(System.Windows.Automation.Provider.IRawElementProviderSimple provider, System.Windows.Automation.StructureChangedEventArgs e) { }
        public static System.IntPtr ReturnRawElementProvider(System.IntPtr hwnd, System.IntPtr wParam, System.IntPtr lParam, System.Windows.Automation.Provider.IRawElementProviderSimple el) { throw null; }
    }
    // Phase 11: Ref assembly uses [ComImport] + [Guid] + [InterfaceType] (no [GeneratedComInterface])
    // to avoid COM source generation in the ref project. The actual implementation uses
    // [GeneratedComInterface] for AOT-compatible COM interop.
    [Guid("159bc72c-4ad3-485e-9637-d7052edf0146")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IDockProvider
    {
        System.Windows.Automation.DockPosition get_DockPosition();
        void SetDockPosition(System.Windows.Automation.DockPosition dockPosition);
    }
    [Guid("d847d3a5-cab0-4a98-8c32-ecb45c59ad24")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IExpandCollapseProvider
    {
        System.Windows.Automation.ExpandCollapseState get_ExpandCollapseState();
        void Collapse();
        void Expand();
    }
    [Guid("d02541f1-fb81-4d64-ae32-f520f8a6dbd1")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IGridItemProvider
    {
        int get_Column();
        int get_ColumnSpan();
        System.Windows.Automation.Provider.IRawElementProviderSimple get_ContainingGrid();
        int get_Row();
        int get_RowSpan();
    }
    [Guid("b17d6187-0907-464b-a168-0ef17a1572b1")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IGridProvider
    {
        int get_ColumnCount();
        int get_RowCount();
        System.Windows.Automation.Provider.IRawElementProviderSimple GetItem(int row, int column);
    }
    [Guid("54fcb24b-e18e-47a2-b4d3-eccbe77599a2")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IInvokeProvider
    {
        void Invoke();
    }
    [Guid("e747770b-39ce-4382-ab30-d8fb3f336f24")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IItemContainerProvider
    {
        [PreserveSig]
        int FindItemByProperty(System.Windows.Automation.Provider.IRawElementProviderSimple startAfter, int propertyId, nint value, out nint retVal);
    }
    [Guid("6278cab1-b556-4a1a-b4e0-418acc523201")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IMultipleViewProvider
    {
        int get_CurrentView();
        [PreserveSig]
        int GetSupportedViews(out nint retVal);
        [return: MarshalAs(UnmanagedType.BStr)]
        string GetViewName(int viewId);
        void SetCurrentView(int viewId);
    }
    [Guid("36dc7aef-33e6-4691-afe1-2be7274b3d33")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IRangeValueProvider
    {
        [return: MarshalAs(UnmanagedType.Bool)]
        bool get_IsReadOnly();
        double get_LargeChange();
        double get_Maximum();
        double get_Minimum();
        double get_SmallChange();
        double get_Value();
        void SetValue(double value);
    }
    [Guid("a407b27b-0f6d-4427-9292-473c7bf93258")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IRawElementProviderAdviseEvents : System.Windows.Automation.Provider.IRawElementProviderSimple
    {
        [PreserveSig]
        int AdviseEventAdded(int eventId, nint properties);
        [PreserveSig]
        int AdviseEventRemoved(int eventId, nint properties);
    }
    [Guid("f7063da8-8359-439c-9297-bbc5299a7d87")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IRawElementProviderFragment : System.Windows.Automation.Provider.IRawElementProviderSimple
    {
        [PreserveSig]
        int get_BoundingRectangle(out nint retVal);
        System.Windows.Automation.Provider.IRawElementProviderFragmentRoot get_FragmentRoot();
        [PreserveSig]
        int GetEmbeddedFragmentRoots(out nint retVal);
        [PreserveSig]
        int GetRuntimeId(out nint retVal);
        System.Windows.Automation.Provider.IRawElementProviderFragment Navigate(System.Windows.Automation.Provider.NavigateDirection direction);
        void SetFocus();
    }
    [Guid("620ce2a5-ab8f-40a9-86cb-de3c75599b58")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IRawElementProviderFragmentRoot : System.Windows.Automation.Provider.IRawElementProviderFragment
    {
        System.Windows.Automation.Provider.IRawElementProviderFragment ElementProviderFromPoint(double x, double y);
        System.Windows.Automation.Provider.IRawElementProviderFragment GetFocus();
    }
    [Guid("1d5df27c-8947-4425-b8d9-79787bb460b8")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IRawElementProviderHwndOverride : System.Windows.Automation.Provider.IRawElementProviderSimple
    {
        System.Windows.Automation.Provider.IRawElementProviderSimple GetOverrideProviderForHwnd(System.IntPtr hwnd);
    }
    [Guid("2360c714-4bf1-4b26-ba65-9b21316127eb")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IScrollItemProvider
    {
        void ScrollIntoView();
    }
    [Guid("b38b8077-1fc3-42a5-8cae-d40c2215055a")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IScrollProvider
    {
        [return: MarshalAs(UnmanagedType.Bool)]
        bool get_HorizontallyScrollable();
        double get_HorizontalScrollPercent();
        double get_HorizontalViewSize();
        [return: MarshalAs(UnmanagedType.Bool)]
        bool get_VerticallyScrollable();
        double get_VerticalScrollPercent();
        double get_VerticalViewSize();
        void Scroll(System.Windows.Automation.ScrollAmount horizontalAmount, System.Windows.Automation.ScrollAmount verticalAmount);
        void SetScrollPercent(double horizontalPercent, double verticalPercent);
    }
    [Guid("2acad808-b2d4-452d-a407-91ff1ad167b2")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface ISelectionItemProvider
    {
        [return: MarshalAs(UnmanagedType.Bool)]
        bool get_IsSelected();
        System.Windows.Automation.Provider.IRawElementProviderSimple get_SelectionContainer();
        void AddToSelection();
        void RemoveFromSelection();
        void Select();
    }
    [Guid("fb8b03af-3bdf-48d4-bd36-1a65793be168")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface ISelectionProvider
    {
        [return: MarshalAs(UnmanagedType.Bool)]
        bool get_CanSelectMultiple();
        [return: MarshalAs(UnmanagedType.Bool)]
        bool get_IsSelectionRequired();
        [PreserveSig]
        int GetSelection(out nint retVal);
    }
    [Guid("29db1a06-02ce-4cf7-9b42-565d4fab20ee")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface ISynchronizedInputProvider
    {
        void Cancel();
        void StartListening(System.Windows.Automation.SynchronizedInputType inputType);
    }
    [Guid("b9734fa6-771f-4d78-9c90-2517999349cd")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface ITableItemProvider : System.Windows.Automation.Provider.IGridItemProvider
    {
        [PreserveSig]
        int GetColumnHeaderItems(out nint retVal);
        [PreserveSig]
        int GetRowHeaderItems(out nint retVal);
    }
    [Guid("9c860395-97b3-490a-b52a-858cc22af166")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface ITableProvider : System.Windows.Automation.Provider.IGridProvider
    {
        System.Windows.Automation.RowOrColumnMajor get_RowOrColumnMajor();
        [PreserveSig]
        int GetColumnHeaders(out nint retVal);
        [PreserveSig]
        int GetRowHeaders(out nint retVal);
    }
    [Guid("3589c92c-63f3-4367-99bb-ada653b77cf2")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface ITextProvider
    {
        System.Windows.Automation.Provider.ITextRangeProvider get_DocumentRange();
        System.Windows.Automation.SupportedTextSelection get_SupportedTextSelection();
        [PreserveSig]
        int GetSelection(out nint retVal);
        [PreserveSig]
        int GetVisibleRanges(out nint retVal);
        System.Windows.Automation.Provider.ITextRangeProvider RangeFromChild(System.Windows.Automation.Provider.IRawElementProviderSimple childElement);
        [PreserveSig]
        int RangeFromPoint(double screenLocationX, double screenLocationY, out nint retVal);
    }
    [Guid("56d00bd0-c4f4-433c-a836-1a52a57e0892")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IToggleProvider
    {
        System.Windows.Automation.ToggleState get_ToggleState();
        void Toggle();
    }
    [Guid("6829ddc4-4f91-4ffa-b86f-bd3e2987cb4c")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface ITransformProvider
    {
        [return: MarshalAs(UnmanagedType.Bool)]
        bool get_CanMove();
        [return: MarshalAs(UnmanagedType.Bool)]
        bool get_CanResize();
        [return: MarshalAs(UnmanagedType.Bool)]
        bool get_CanRotate();
        void Move(double x, double y);
        void Resize(double width, double height);
        void Rotate(double degrees);
    }
    [Guid("c7935180-6fb3-4201-b174-7df73adbf64a")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IValueProvider
    {
        [return: MarshalAs(UnmanagedType.Bool)]
        bool get_IsReadOnly();
        [return: MarshalAs(UnmanagedType.BStr)]
        string get_Value();
        void SetValue([MarshalAs(UnmanagedType.BStr)] string value);
    }
    [Guid("cb98b665-2d35-4fac-ad35-f3c60d0c0b8b")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IVirtualizedItemProvider
    {
        void Realize();
    }
    [Guid("987df77b-db06-4d77-8f8a-86a9c3bb90b9")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [ComImport]
    public interface IWindowProvider
    {
        System.Windows.Automation.WindowInteractionState get_InteractionState();
        [return: MarshalAs(UnmanagedType.Bool)]
        bool get_IsModal();
        [return: MarshalAs(UnmanagedType.Bool)]
        bool get_IsTopmost();
        [return: MarshalAs(UnmanagedType.Bool)]
        bool get_Maximizable();
        [return: MarshalAs(UnmanagedType.Bool)]
        bool get_Minimizable();
        System.Windows.Automation.WindowVisualState get_VisualState();
        void Close();
        void SetVisualState(System.Windows.Automation.WindowVisualState state);
        [return: MarshalAs(UnmanagedType.Bool)]
        bool WaitForInputIdle(int milliseconds);
    }
    public enum NavigateDirection
    {
        Parent = 0,
        NextSibling = 1,
        PreviousSibling = 2,
        FirstChild = 3,
        LastChild = 4,
    }
}
