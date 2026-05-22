# ColorEmojiTest — reference sample for emoji-capable AOT WPF

A second AOT-published WPF sample (sibling to `../wpfaot/`) that exercises the
COLR/CPAL colour-emoji rendering added to the WPF fork on the `ibebbs/emoji`
branch. Runs as a single 55 MB native executable with five WPF native helper
DLLs (~63 MB total, six files); no .NET runtime install required on the target.

The sample is intentionally feature-light — its purpose is to demonstrate:

1. Coloured emoji in standard WPF controls (`TextBlock`, `TextBox`, mixed
   `Run`-like layouts) without any per-call-site opt-in.
2. The fork's COLRv0 and COLRv1 rendering paths and how they detect each other
   at runtime (`IDWriteFontFace7::CreatePaintReader` succeeded vs. unavailable).
3. The `ColorEmojiPerf` always-on counters (`Reset`/`Snapshot`) for diagnosing
   walker cost, cache hit rates, brushes built, and time spent in
   `BuildGlyphDrawing` / `ComputeGlyphOutline`.
4. The AOT publish + trimmer-root pattern from
   [`integration-guide.md`](../integration-guide.md) for an app whose only
   distinctive requirement is "make standard text controls show colour emoji".

## What you see when you run it

The window lays out the same content five ways — `TextBlock` with inline mixed
text + emoji, mixed-foreground `TextBlock` runs, an editable `TextBox`, a row
of palette-test hearts, and a plain-text line for reference — then runs eight
automated colour assertions sampled from the rendered output. The result
shows up in the title bar (`5/8` or `8/8 pass`) and a panel at the bottom
prints:

- The OS / .NET / forked-WPF versions actually in use.
- A COLRv1 diagnostic — `✅ IDWriteFontFace7::CreatePaintReader succeeded`
  on Win11 22H2+, otherwise `⚠ COLRv0 layer path`.
- Per-assertion sampled RGB vs. expected.
- Three perf snapshots: WPF's initial-paint cost, a `RenderTargetBitmap`
  rasterize baseline, and a 10-iteration stress harness using fresh
  `DrawingVisual`s (the only path that genuinely re-invokes the COLRv1
  walker; `rtb.Render` just rasterizes cached render data).

A PNG snapshot of the window is also written to `%TEMP%\coloremoji-test.png`.

## Build prerequisites

Same as the calculator sample in `../wpfaot/`:

- Visual Studio 2022 BuildTools with the C++ workload (`link.exe` / `lib.exe`
  are required by ILC's native linker).
- The WPF fork built once via the usual `wpf\build.cmd` recipe; the fork's
  packaging output at `..\wpf\artifacts\packaging\Release\Microsoft.DotNet.Wpf.GitHub\lib\net10.0\`
  is what this project references.

## Build & run

```cmd
:: From a plain cmd.exe, anywhere:
publish-aot.cmd
```

The recipe in [`publish-aot.cmd`](publish-aot.cmd) sources `VsDevCmd.bat`,
points `DOTNET_ROOT` at the fork's pinned `.dotnet/`, sets `WpfRepoRoot`,
and runs `dotnet publish` with `IlcUseEnvironmentalTools=true` so ILC picks
up the VS-supplied linker.

Output lands at:
```
bin\x64\Release\net10.0-windows\win-x64\publish\ColorEmojiTest.exe
```

Then just run it:
```cmd
.\bin\x64\Release\net10.0-windows\win-x64\publish\ColorEmojiTest.exe
```

For a non-AOT debug iteration (much faster build, no native linker):

```cmd
dotnet build -c Debug
.\bin\x64\Debug\net10.0-windows\win-x64\ColorEmojiTest.exe
```

## What's in this folder

| File | Purpose |
|------|---------|
| `ColorEmojiTest.csproj` | Sets `PublishAot=true`, `_SuppressWpfTrimError=true`, the five feature switches, references the fork via `$(WpfRepoRoot)`. |
| `App.xaml` / `App.xaml.cs` | Minimal application entry. No global resources. |
| `MainWindow.xaml` / `MainWindow.xaml.cs` | UI + colour-assertion harness + perf snapshot rendering. |
| `TrimmerRoots.xml` | Trimmer descriptors: app XAML root types, `ColorEmojiPerf` (reflection target), and the WPF infrastructure types listed in [`integration-guide.md`](../integration-guide.md) §3. |
| `publish-aot.cmd` | One-shot AOT publish script that sets up VsDevCmd + DOTNET_ROOT and invokes `dotnet publish`. |
| `README.md` | This file. |

## Notes on the diagnostic facilities the sample relies on

- **`ColorEmojiPerf`** (in `PresentationCore`, namespace
  `MS.Internal.Text.TextInterface`) — internal-by-design but the sample
  reaches it via reflection (`Assembly.GetType` + `GetMethod`). The
  `TrimmerRoots.xml` entry that preserves it is explicitly required;
  without it the trimmer would drop the type and the perf panel would read
  "perf snapshot unavailable".
- **`WPFAOT_COLORV1_DEBUG=1`** environment variable — set this before
  launch if you want a paint-tree trace of the COLRv1 walker; output goes
  to `%TEMP%\wpfaot-colorv1.log`. The walker call sites guard their string
  interpolation on this flag, so leaving it unset is the right choice for
  any perf measurement.

## Related

- The colour-emoji fork changes themselves live on the `ibebbs/emoji`
  branch of the WPF fork (two commits — COLRv0 and COLRv1).
- The calculator sample at `../wpfaot/` demonstrates the broader AOT
  publish pattern with `{CompiledBinding}` + `ICommand` + custom font
  loaders. Use this folder when you specifically want to validate the
  colour-emoji path.
