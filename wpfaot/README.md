# wpfaot – WPF Native AOT test app

This is a minimal WPF application that references the WPF assemblies built from the sibling **wpf** fork. It is used to surface AOT and trimming warnings so the WPF fork can be iteratively fixed for Native AOT compatibility.

## Prerequisites

- **.NET 10 SDK** (wpfaot and the wpf fork are currently aligned to `net10.0` / `net10.0-windows` so AOT publish runs on machines with .NET 10 only).
- **Using framework WPF for AOT publish**: The app currently uses **framework WPF** (not the fork) because the wpf fork requires Arcade + Visual Studio C++ (DirectWriteForwarder) to build from source. To use the fork instead, uncomment the `ProjectReference` in `wpfaot.csproj`, build the wpf repo (e.g. `wpf\build.cmd -build` or from Visual Studio), then build/publish wpfaot.

## Build and run (non-AOT)

```bash
cd wpfaot
dotnet build -c Release
dotnet run -c Release --no-build
```

## Publish for Native AOT (to collect warnings)

```bash
cd wpfaot
dotnet publish -r win-x64 -c Release
```

The publish step will run the AOT compiler and report trim/AOT warnings. Use these warnings to drive fixes in the **wpf** folder. The published output is under `bin\Release\net11.0\win-x64\publish\`.

## Configuration

- **PublishAot**: `true` – enables Native AOT compilation on publish.
- **IsAotCompatible**, **EnableTrimAnalyzer**, **EnableAotAnalyzer**: `true` – enable analyzers so warnings appear during build and editing where possible.
