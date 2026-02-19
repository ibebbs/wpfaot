# Integration Guide: Using the WPF Native AOT Fork in Your Project

This guide is intended to be read by an AI agent or developer integrating the WPF Native AOT fork into an existing WPF application. It provides precise, step-by-step instructions for referencing the fork's pre-built binaries and configuring the project for Native AOT publishing.

**What is Native AOT?** [Native AOT](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/) compiles .NET applications ahead-of-time directly to native machine code, eliminating the JIT compiler at runtime for faster startup, lower memory usage, and single-file deployment.

**Source repository**: [github.com/ibebbs/wpfaot](https://github.com/ibebbs/wpfaot)

---

## Prerequisites

- **.NET 10 SDK** (10.0.200-preview or later) — [download](https://dotnet.microsoft.com/download/dotnet/10.0)
- **Windows 10** (build 19041+) or **Windows 11**
- **Pre-built WPF fork binaries** — a folder containing the fork's DLLs and the `CompiledBinding.Generator.dll` analyzer. You should have received these from the team; the folder contains files like `PresentationFramework.dll`, `PresentationCore.dll`, `WindowsBase.dll`, etc.

---

## Step 1: Place the binaries

Place the provided WPF fork binaries in a known location accessible to your project. For example:

```
C:\WpfAotBinaries\
├── lib\
│   ├── PresentationFramework.dll
│   ├── PresentationCore.dll
│   ├── WindowsBase.dll
│   ├── System.Xaml.dll
│   ├── DirectWriteForwarder.dll
│   ├── PresentationFramework.Aero2.dll
│   └── ... (other WPF assemblies)
└── analyzers\
    └── CompiledBinding.Generator.dll
```

The exact folder structure may vary depending on how the binaries are distributed. Adjust the paths in the steps below accordingly.

---

## Step 2: Configure your .csproj

Make the following changes to your WPF application's `.csproj` file.

### 2.1 Add the WPF fork reference

Add a `PropertyGroup` defining the path to the binaries, and a `Reference` item group to load them. Place this **before** your existing `PropertyGroup`:

```xml
<!-- WPF Native AOT fork: reference pre-built assemblies -->
<PropertyGroup>
  <!-- CHANGE THIS to the path where the fork binaries are located -->
  <WpfForkLibPath>C:\WpfAotBinaries\lib</WpfForkLibPath>
</PropertyGroup>

<!-- Override framework WPF with fork assemblies -->
<ItemGroup>
  <Reference Include="$(WpfForkLibPath)\*.dll" />
</ItemGroup>
```

### 2.2 Enable Native AOT and trimming

Add these properties to your main `PropertyGroup`:

```xml
<PropertyGroup>
  <TargetFramework>net10.0-windows</TargetFramework>
  <UseWPF>true</UseWPF>
  <OutputType>WinExe</OutputType>

  <!-- Native AOT configuration -->
  <PublishAot>true</PublishAot>
  <IsAotCompatible>true</IsAotCompatible>
  <_SuppressWpfTrimError>true</_SuppressWpfTrimError>
  <EnableTrimAnalyzer>true</EnableTrimAnalyzer>
  <EnableAotAnalyzer>true</EnableAotAnalyzer>
</PropertyGroup>
```

### 2.3 Add trimmer root descriptor

```xml
<ItemGroup>
  <TrimmerRootDescriptor Include="TrimmerRoots.xml" />
</ItemGroup>
```

### 2.4 Configure feature switches

These switches disable COM-based WPF subsystems that are not yet AOT-compatible. When set to `Value="false"` with `Trim="true"`, the ILC trimmer eliminates all code behind the switch, reducing binary size and preventing runtime crashes.

```xml
<ItemGroup>
  <!-- Set Value="true" for any feature your app actually needs.
       Note: features set to "true" that use COM may crash in AOT
       unless COM source generation has been implemented for them. -->
  <RuntimeHostConfigurationOption Include="System.Windows.Features.SpellCheck"    Value="false" Trim="true" />
  <RuntimeHostConfigurationOption Include="System.Windows.Features.Printing"      Value="false" Trim="true" />
  <RuntimeHostConfigurationOption Include="System.Windows.Features.DragDrop"      Value="false" Trim="true" />
  <RuntimeHostConfigurationOption Include="System.Windows.Features.TextServices"  Value="false" Trim="true" />
  <RuntimeHostConfigurationOption Include="System.Windows.Features.Accessibility" Value="false" Trim="true" />
</ItemGroup>
```

**Feature switch reference:**

| Switch | Controls | Safe to enable in AOT? |
|--------|----------|----------------------|
| `System.Windows.Features.SpellCheck` | Windows spell-check COM API | No — COM source gen not done |
| `System.Windows.Features.Printing` | System.Printing / XPS / IStream COM | No — COM source gen not done |
| `System.Windows.Features.DragDrop` | OLE drag-drop (RegisterDragDrop) | No — COM source gen not done |
| `System.Windows.Features.TextServices` | TSF/IME input method framework | No — COM source gen not done |
| `System.Windows.Features.Accessibility` | UI Automation / screen readers | Partially — interfaces converted, integration in progress |

### 2.5 Add CompiledBinding source generator (optional, recommended)

The `{CompiledBinding}` markup extension provides reflection-free data binding in AOT. If you want to use it, reference the provided analyzer DLL:

```xml
<!-- CompiledBinding source generator -->
<ItemGroup>
  <!-- CHANGE THIS to the path where the analyzer DLL is located -->
  <Analyzer Include="C:\WpfAotBinaries\analyzers\CompiledBinding.Generator.dll" />
</ItemGroup>

<!-- Feed XAML files to the source generator -->
<ItemGroup>
  <AdditionalFiles Include="**\*.xaml" />
</ItemGroup>
```

---

## Step 3: Create TrimmerRoots.xml

Create a file named `TrimmerRoots.xml` in your project root. This file tells the ILC trimmer which types must be preserved at runtime.

The file has two sections:
1. **Your app's types** — XAML root types, ViewModels, and any types referenced by `{x:Type}` or `{CompiledBinding}` in XAML
2. **WPF infrastructure types** — theme types, BAML converters, and core assemblies (copy these verbatim)

```xml
<?xml version="1.0" encoding="utf-8"?>
<linker>

  <!-- ============================================================
       SECTION 1: YOUR APP'S TYPES
       Add every type that appears in XAML as a root element, DataContext,
       {x:Type} target, or {CompiledBinding Type=...} target.
       BAML resolves these by name at runtime; if trimmed, the app crashes.
       ============================================================ -->
  <assembly fullname="YOUR_ASSEMBLY_NAME">
    <!-- XAML root types (every Window, Page, UserControl, App) -->
    <type fullname="YourNamespace.App" preserve="all" />
    <type fullname="YourNamespace.MainWindow" preserve="all" />
    <!-- Add other windows/pages/user controls here -->

    <!-- ViewModels referenced via {x:Type} in {CompiledBinding} -->
    <!-- <type fullname="YourNamespace.ViewModels.MainViewModel" preserve="all" /> -->

    <!-- ICommand implementations used in {CompiledBinding} -->
    <!-- <type fullname="YourNamespace.DelegateCommand" preserve="all" /> -->
  </assembly>

  <!-- ============================================================
       SECTION 2: WPF INFRASTRUCTURE (copy verbatim)
       These types are required by WPF's theme system, BAML reader,
       and runtime type resolution. Do not remove entries from this
       section unless you know the type is unused.
       ============================================================ -->

  <!-- PresentationFramework: targeted type preservation -->
  <assembly fullname="PresentationFramework">
    <!-- {x:Static} targets in Aero2 theme BAML -->
    <type fullname="System.Windows.SystemColors" preserve="all" />
    <type fullname="System.Windows.SystemParameters" preserve="all" />
    <type fullname="System.Windows.SystemFonts" preserve="all" />
    <type fullname="System.Windows.Controls.ToolBar" preserve="all" />
    <type fullname="System.Windows.Controls.MenuItem" preserve="all" />
    <type fullname="System.Windows.Controls.Primitives.StatusBar" preserve="all" />
    <type fullname="System.Windows.Controls.Primitives.ScrollBar" preserve="all" />
    <type fullname="System.Windows.Controls.Slider" preserve="all" />
    <type fullname="System.Windows.Controls.GridView" preserve="all" />
    <type fullname="System.Windows.Controls.DataGrid" preserve="all" />
    <type fullname="System.Windows.Controls.DataGridColumnHeader" preserve="all" />
    <type fullname="System.Windows.Controls.DataGridComboBoxColumn" preserve="all" />
    <type fullname="System.Windows.Controls.CalendarItem" preserve="all" />
    <type fullname="System.Windows.Data.RelativeSource" preserve="all" />

    <!-- Enum types used via {x:Static} in theme BAML -->
    <type fullname="System.Windows.Visibility" preserve="all" />
    <type fullname="System.Windows.Controls.DataGridHeadersVisibility" preserve="all" />
    <type fullname="System.Windows.Controls.SelectiveScrollingOrientation" preserve="all" />

    <!-- Internal types referenced from theme BAML -->
    <type fullname="MS.Internal.FrameworkAppContextSwitches" preserve="all" />

    <!-- Converters used in theme BAML -->
    <type fullname="System.Windows.Controls.BooleanToVisibilityConverter" preserve="all" />
    <type fullname="System.Windows.Controls.BorderGapMaskConverter" preserve="all" />
    <type fullname="System.Windows.Controls.MenuScrollingVisibilityConverter" preserve="all" />
    <type fullname="System.Windows.Navigation.JournalEntryUnifiedViewConverter" preserve="all" />
    <type fullname="System.Windows.Navigation.JournalEntryListConverter" preserve="all" />

    <!-- BAML internal converters (Setter/Trigger/Template processing) -->
    <type fullname="System.Windows.Markup.SetterTriggerConditionValueConverter" preserve="all" />
    <type fullname="System.Windows.Markup.TemplateKeyConverter" preserve="all" />
    <type fullname="System.Windows.Markup.DependencyPropertyConverter" preserve="all" />
    <type fullname="System.Windows.Markup.EventSetterHandlerConverter" preserve="all" />
    <type fullname="System.Windows.Markup.XamlBackgroundReader" preserve="all" />
    <type fullname="System.Windows.TemplateContentLoader" preserve="all" />

    <!-- BAML "stream types" not in the KnownTypes table (759 entries) -->
    <type fullname="System.Windows.Controls.Calendar" preserve="all" />
    <type fullname="System.Windows.Controls.Primitives.CalendarItem" preserve="all" />
    <type fullname="System.Windows.Controls.Primitives.CalendarDayButton" preserve="all" />
    <type fullname="System.Windows.Controls.Primitives.CalendarButton" preserve="all" />
    <type fullname="System.Windows.Controls.Primitives.DataGridCellsPresenter" preserve="all" />
    <type fullname="System.Windows.Controls.Primitives.DataGridRowHeader" preserve="all" />
    <type fullname="System.Windows.Controls.DatePicker" preserve="all" />
    <type fullname="System.Windows.Controls.Primitives.DatePickerTextBox" preserve="all" />

    <!-- CompiledBinding types (only needed if using {CompiledBinding}) -->
    <type fullname="System.Windows.Data.CompiledBindingExtension" preserve="all" />
    <type fullname="System.Windows.Data.CompiledBindingAccessor" preserve="all" />
    <type fullname="System.Windows.Data.CompiledBindingRegistry" preserve="all" />
  </assembly>

  <!-- TypeConverters used by theme BAML triggers (e.g. IsEnabled, IsMouseOver) -->
  <assembly fullname="System.ComponentModel.TypeConverter">
    <type fullname="System.ComponentModel.BooleanConverter" preserve="all" />
  </assembly>

  <!-- Core WPF assemblies: include as roots to preserve metadata -->
  <assembly fullname="PresentationCore" />
  <assembly fullname="WindowsBase" />
  <assembly fullname="DirectWriteForwarder" />
  <assembly fullname="System.Xaml" />

  <!-- Aero2 theme: loaded by Assembly.Load at runtime.
       Add other themes if targeting older Windows:
       PresentationFramework.Aero, PresentationFramework.Classic,
       PresentationFramework.Luna, PresentationFramework.Royale -->
  <assembly fullname="PresentationFramework.Aero2" />
</linker>
```

---

## Step 4: Update XAML bindings (optional, recommended)

Standard `{Binding}` works in AOT if view model types are preserved in `TrimmerRoots.xml`, but it uses runtime reflection. The `{CompiledBinding}` markup extension generates direct property access code at compile time — no reflection at runtime.

### Converting from `{Binding}` to `{CompiledBinding}`

**Before:**

```xml
<Window xmlns:local="clr-namespace:YourNamespace"
        DataContext="{...}">
  <TextBlock Text="{Binding Title}" />
  <TextBox Text="{Binding Name, Mode=TwoWay}" />
  <Button Command="{Binding SaveCommand}" />
</Window>
```

**After:**

```xml
<Window xmlns:local="clr-namespace:YourNamespace"
        DataContext="{...}">
  <TextBlock Text="{CompiledBinding Type={x:Type local:MyViewModel}, Path=Title}" />
  <TextBox Text="{CompiledBinding Type={x:Type local:MyViewModel}, Path=Name, Mode=TwoWay}" />
  <Button Command="{CompiledBinding Type={x:Type local:MyViewModel}, Path=SaveCommand}" />
</Window>
```

**Key differences:**
- Each binding explicitly declares its source type via `Type={x:Type ...}`
- No `xmlns` prefix needed — `CompiledBinding` is in the default WPF XAML namespace
- The source generator scans XAML files and emits strongly-typed accessor lambdas registered via `[ModuleInitializer]` before `Main()` runs
- Supported: `OneWay`, `TwoWay`, `OneTime` modes, `ICommand`, `IValueConverter`, `UpdateSourceTrigger`
- Not yet supported: dotted paths (`Address.City`), collection bindings, `MultiBinding`, `RelativeSource`, `ElementName`, `StringFormat`, indexers

**Important:** Every type used in `{x:Type}` within `{CompiledBinding}` must be preserved in `TrimmerRoots.xml` (Section 1).

If you prefer not to convert bindings, standard `{Binding}` still works — just ensure all bound view model types are in `TrimmerRoots.xml`.

---

## Step 5: Publish

```powershell
dotnet publish -r win-x64 -c Release
```

The native executable is at:

```
bin\Release\net10.0-windows\win-x64\publish\YourApp.exe
```

Expected binary size: ~55 MB (varies with app complexity and which features are enabled).

---

## Step 6: Verify

```powershell
# Run the app
Start-Process "bin\Release\net10.0-windows\win-x64\publish\YourApp.exe"

# Check for .NET Runtime crash events
Get-WinEvent -FilterHashtable @{
    LogName = 'Application'
    ProviderName = '.NET Runtime'
} -MaxEvents 5 -ErrorAction SilentlyContinue | Format-List TimeCreated, Id, Message

# Check for trimmed type failures (written by the fork in AOT mode)
if (Test-Path "$env:TEMP\wpfaot-trimmed-types.log") {
    Get-Content "$env:TEMP\wpfaot-trimmed-types.log"
}
```

---

## Troubleshooting

### Type resolution crash at runtime

**Symptom:** `ArgumentException: 'SomeType' StaticExtension value cannot be resolved` or `InvalidOperationException: Cannot resolve assembly type 'SomeType'`.

**Cause:** The trimmer removed a type that WPF resolves by name at runtime (typically from theme BAML or `{x:Static}`).

**Fix:** Check `%TEMP%\wpfaot-trimmed-types.log` for the missing type name. Add it to `TrimmerRoots.xml`:

```xml
<assembly fullname="PresentationFramework">
  <type fullname="The.Missing.TypeName" preserve="all" />
</assembly>
```

### New control types cause crashes

**Symptom:** Adding a new WPF control (e.g., `ListView`, `TreeView`, `RichTextBox`) to your XAML causes a crash on the first render.

**Cause:** Each control's theme style may reference types not in the trimmer roots via triggers (e.g., `BooleanConverter` for `IsEnabled` triggers) or `{x:Static}` references.

**Fix:** Run the app with diagnostics enabled to identify the missing type:

```powershell
$env:WpfAotDiagnostics = "1"
.\YourApp.exe
# Check: $env:TEMP\wpfaot-render.log
# Check: $env:TEMP\wpfaot-trimmed-types.log
```

Add the missing type(s) to `TrimmerRoots.xml` and republish.

### COM NotSupportedException

**Symptom:** `NotSupportedException: COM Interop requires ComWrapper instance registered for marshalling`.

**Cause:** A code path is using built-in COM interop, which is disabled in Native AOT. This happens when a feature switch is set to `true` but the COM source generation for that subsystem hasn't been implemented.

**Fix:** Set the corresponding feature switch to `Value="false"` in your `.csproj`, or avoid the feature in AOT builds.

### WinRT / ThemeManager crash

**Symptom:** `TypeInitializationException` in `ThemeManager` or `UISettings` during startup.

**Cause:** The fork catches `NotSupportedException` from WinRT COM in `UISettings.GetWinRTInstance()`. If you see this crash, you may be using an older version of the fork binaries.

**Fix:** Ensure you're using the latest fork binaries.

---

## What works in Native AOT

| Feature | Status |
|---------|--------|
| Window with Aero2 theme | Working |
| Text rendering (system fonts) | Working |
| Text rendering (embedded/URI fonts) | Working |
| `{Binding}` (with preserved types) | Working |
| `{CompiledBinding}` (no reflection) | Working — OneWay, TwoWay, ICommand |
| Button, TextBox, TextBlock | Working |
| Keyboard input and focus | Working |
| DispatcherTimer | Working |

## What does NOT work in Native AOT

| Feature | Status | Workaround |
|---------|--------|------------|
| Drag and drop | Disabled via feature switch | None yet — COM source gen needed |
| TSF / IME | Disabled via feature switch | None yet — COM source gen needed |
| Spell checking | Disabled via feature switch | None yet — COM source gen needed |
| Printing | Disabled via feature switch | None yet — COM source gen needed |
| UI Automation / Accessibility | In progress | Disable via feature switch |
| Taskbar / JumpList | Not gated — will crash | Do not use in AOT builds |
| ActiveX / PeoplePicker | Not gated — will crash | Do not use in AOT builds |
| Partial-trust XAML | Not supported | Use full trust only |
| Dynamic assembly loading | Not supported | Reference all assemblies at build time |

---

## Complete .csproj example

Below is a minimal but complete `.csproj` for a WPF app using the Native AOT fork with pre-built binaries:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <!-- WPF fork binaries -->
  <PropertyGroup>
    <!-- CHANGE THIS to the folder containing the pre-built fork DLLs -->
    <WpfForkLibPath>C:\WpfAotBinaries\lib</WpfForkLibPath>
    <!-- CHANGE THIS to the folder containing CompiledBinding.Generator.dll -->
    <WpfForkAnalyzersPath>C:\WpfAotBinaries\analyzers</WpfForkAnalyzersPath>
  </PropertyGroup>

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWPF>true</UseWPF>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>

    <!-- Native AOT -->
    <PublishAot>true</PublishAot>
    <IsAotCompatible>true</IsAotCompatible>
    <_SuppressWpfTrimError>true</_SuppressWpfTrimError>
    <EnableTrimAnalyzer>true</EnableTrimAnalyzer>
    <EnableAotAnalyzer>true</EnableAotAnalyzer>
  </PropertyGroup>

  <!-- Trimmer roots -->
  <ItemGroup>
    <TrimmerRootDescriptor Include="TrimmerRoots.xml" />
  </ItemGroup>

  <!-- Feature switches: disable unused COM subsystems -->
  <ItemGroup>
    <RuntimeHostConfigurationOption Include="System.Windows.Features.SpellCheck"    Value="false" Trim="true" />
    <RuntimeHostConfigurationOption Include="System.Windows.Features.Printing"      Value="false" Trim="true" />
    <RuntimeHostConfigurationOption Include="System.Windows.Features.DragDrop"      Value="false" Trim="true" />
    <RuntimeHostConfigurationOption Include="System.Windows.Features.TextServices"  Value="false" Trim="true" />
    <RuntimeHostConfigurationOption Include="System.Windows.Features.Accessibility" Value="false" Trim="true" />
  </ItemGroup>

  <!-- WPF fork assemblies -->
  <ItemGroup>
    <Reference Include="$(WpfForkLibPath)\*.dll" />
  </ItemGroup>

  <!-- CompiledBinding source generator (optional — remove if not using {CompiledBinding}) -->
  <ItemGroup>
    <Analyzer Include="$(WpfForkAnalyzersPath)\CompiledBinding.Generator.dll" />
  </ItemGroup>
  <ItemGroup>
    <AdditionalFiles Include="**\*.xaml" />
  </ItemGroup>

</Project>
```
