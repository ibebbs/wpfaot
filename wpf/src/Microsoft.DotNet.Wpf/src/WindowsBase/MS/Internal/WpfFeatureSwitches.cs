// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Phase 9: Trimmer-friendly feature switches for WPF COM subsystems.
// Each feature switch allows app developers to disable entire subsystems via
// RuntimeHostConfigurationOption, enabling the trimmer/ILC to dead-code-eliminate
// the guarded code paths and reduce binary size.
//
// Usage in app .csproj:
//   <RuntimeHostConfigurationOption Include="System.Windows.Features.SpellCheck"
//                                   Value="false" Trim="true" />
//
// When Trim="true" and Value="false", the trimmer substitutes the property to
// always return false, enabling dead-code elimination of everything behind the guard.
// Features default to enabled (true) so existing apps work unchanged.

using System;
using System.Diagnostics.CodeAnalysis;

namespace MS.Internal
{
    internal static class WpfFeatureSwitches
    {
        /// <summary>
        /// Controls whether OLE drag-and-drop is enabled.
        /// Drag-and-drop requires COM interop (RegisterDragDrop, IOleDropTarget, IDataObject).
        /// When disabled, drop target registration is silently skipped.
        /// </summary>
        [FeatureSwitchDefinition("System.Windows.Features.DragDrop")]
        internal static bool IsDragDropSupported
        {
            get
            {
                if (AppContext.TryGetSwitch("System.Windows.Features.DragDrop", out bool value))
                    return value;
                return true;
            }
        }

        /// <summary>
        /// Controls whether Text Services Framework (TSF/IME) integration is enabled.
        /// TSF requires COM interop (ITfThreadMgr, ITfDocumentMgr, ITextStoreACP2, etc.).
        /// When disabled, TSF loading is skipped and input method integration is no-op.
        /// </summary>
        [FeatureSwitchDefinition("System.Windows.Features.TextServices")]
        internal static bool IsTextServicesSupported
        {
            get
            {
                if (AppContext.TryGetSwitch("System.Windows.Features.TextServices", out bool value))
                    return value;
                return true;
            }
        }

        /// <summary>
        /// Controls whether spell checking is enabled.
        /// Spell checking requires COM interop (ISpellChecker, ISpellCheckerFactory).
        /// When disabled, spell check initialization returns null and spell checking is no-op.
        /// </summary>
        [FeatureSwitchDefinition("System.Windows.Features.SpellCheck")]
        internal static bool IsSpellCheckSupported
        {
            get
            {
                if (AppContext.TryGetSwitch("System.Windows.Features.SpellCheck", out bool value))
                    return value;
                return true;
            }
        }

        /// <summary>
        /// Controls whether XPS/printing support is enabled.
        /// Printing uses COM interop (IStream, print ticket provider).
        /// When disabled, printing-related COM operations are skipped.
        /// </summary>
        [FeatureSwitchDefinition("System.Windows.Features.Printing")]
        internal static bool IsPrintingSupported
        {
            get
            {
                if (AppContext.TryGetSwitch("System.Windows.Features.Printing", out bool value))
                    return value;
                return true;
            }
        }

        /// <summary>
        /// Controls whether WISP-based stylus/pen input (PenIMC) is enabled.
        /// PenIMC requires COM interop (IPimcManager3, IPimcTablet3) via a native
        /// in-process COM server (PenIMC_cor3.dll).  When disabled, the WISP stylus
        /// stack is not initialized and stylus/pen tablet enumeration is skipped.
        /// Touch and pointer input via the WM_POINTER stack are unaffected.
        /// </summary>
        [FeatureSwitchDefinition("System.Windows.Features.Stylus")]
        internal static bool IsStylusSupported
        {
            get
            {
                if (AppContext.TryGetSwitch("System.Windows.Features.Stylus", out bool value))
                    return value;
                return true;
            }
        }

        /// <summary>
        /// Controls whether UI Automation / accessibility features are enabled.
        /// Accessibility uses COM interop for UIA error info and automation peers.
        /// When disabled, automation focus events and UIA error info queries are skipped.
        /// </summary>
        [FeatureSwitchDefinition("System.Windows.Features.Accessibility")]
        internal static bool IsAccessibilitySupported
        {
            get
            {
                if (AppContext.TryGetSwitch("System.Windows.Features.Accessibility", out bool value))
                    return value;
                return true;
            }
        }
    }
}
