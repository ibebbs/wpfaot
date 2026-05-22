#nullable enable annotations

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ColorEmojiTest;

public partial class MainWindow : System.Windows.Window
{
    public MainWindow()
    {
        InitializeComponent();

        var os = Environment.OSVersion.Version;
        OsBanner.Text = $"OS: Windows {os.Major}.{os.Minor} build {os.Build}    .NET: {Environment.Version}    " +
                        $"WPF (forked): {GetForkedAssemblyVersion()}";

        ContentRendered += (_, _) => Dispatcher.BeginInvoke(
            System.Windows.Threading.DispatcherPriority.ApplicationIdle,
            new Action(RunAssertionsAndSnapshot));
    }

    private static string GetForkedAssemblyVersion()
    {
        try
        {
            var asm = typeof(System.Windows.Media.GlyphRun).Assembly;
            var ver = asm.GetName().Version;
            var loc = asm.Location;
            return $"{ver}  ({loc})";
        }
        catch { return "(unknown)"; }
    }

    private void RunAssertionsAndSnapshot()
    {
        int w = (int)ActualWidth;
        int h = (int)ActualHeight;
        if (w <= 0 || h <= 0) return;

        // ---- Perf measurement: initial layout cost ----
        // The COLRv1 walker has already run during WPF's startup layout pass (before our
        // ContentRendered callback fired). Capture its counter snapshot BEFORE we reset
        // anything — this is the cost of "first paint" and is what users perceive as the
        // initial jank.
        string initialSnap = SnapshotEmojiPerf();

        // ---- Perf measurement: rasterization cost ----
        // RenderTargetBitmap.Render only rasterizes existing render data; it doesn't re-invoke
        // OnRender, so the walker doesn't fire here. This measures the composition cost.
        ResetEmojiPerf();
        var rasterSw = Stopwatch.StartNew();
        var rtb = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
        rtb.Render(this);
        rasterSw.Stop();
        long rasterMs = rasterSw.ElapsedMilliseconds;

        // ---- Perf measurement: stress test (cache hit benchmark) ----
        // Fresh DrawingVisuals genuinely re-invoke OnRender → DrawGlyphRun → COLRv1 walker.
        // First iteration is cold (cache empty), iterations 2..N should hit the typeface
        // cache and skip the walker entirely. Counters should show:
        //   cold iter:    glyphs built > 0, drawing-cache 0% hit
        //   subsequent:   glyphs built = 0, drawing-cache ~100% hit
        ResetEmojiPerf();
        const int stressIters = 10;
        var stressSw = Stopwatch.StartNew();
        for (int i = 0; i < stressIters; i++)
        {
            RenderEmojiBatch();
        }
        stressSw.Stop();
        string stressSnap = SnapshotEmojiPerf();
        double stressAvgMs = stressSw.ElapsedMilliseconds / (double)stressIters;

        var checks = new List<(string Label, FrameworkElement Target, byte ExpR, byte ExpG, byte ExpB)>
        {
            ("❤  red    ", HeartRed,    220,  50,  50),
            ("💛 yellow ", HeartYellow, 240, 200,  50),
            ("💚 green  ", HeartGreen,   30, 180,  90),
            ("💙 blue   ", HeartBlue,    40, 130, 230),
            ("💜 purple ", HeartPurple, 160,  90, 200),
            ("🖤 black  ", HeartBlack,   45,  45,  45),
        };

        var sb = new StringBuilder();
        sb.AppendLine();
        int pass = 0;
        foreach (var c in checks)
        {
            (byte r, byte g, byte b) = SampleAverageColor(rtb, c.Target, sampleSize: 8);
            bool ok = WithinTolerance(r, g, b, c.ExpR, c.ExpG, c.ExpB, tol: 80);
            if (ok) pass++;
            string status = ok ? "PASS" : "FAIL";
            sb.AppendLine($"  [{status}] {c.Label} sampled rgb=({r,3},{g,3},{b,3})  expected≈({c.ExpR,3},{c.ExpG,3},{c.ExpB,3})");
        }

        AppendForegroundCheck(sb, rtb, "Indigo  text", RunIndigo,   expR:  72, expG:  61, expB: 139, ref pass);
        AppendForegroundCheck(sb, rtb, "Crimson text", RunCrimson,  expR: 220, expG:  20, expB:  60, ref pass);

        int total = checks.Count + 2;
        sb.Insert(0, $"  {pass}/{total} passed");

        sb.AppendLine();
        sb.AppendLine($"  initial layout (WPF startup; cold cache):");
        sb.AppendLine($"    {initialSnap}");
        sb.AppendLine($"  rasterize cost ({rasterMs} ms): RenderTargetBitmap replay, walker not re-invoked");
        sb.AppendLine($"    {SnapshotEmojiPerf()}");
        sb.AppendLine($"  stress × {stressIters} fresh DrawingVisuals (avg {stressAvgMs:F1} ms/iter):");
        sb.AppendLine($"    {stressSnap}");

        TestResults.Text = sb.ToString();
        TestResults.Foreground = pass == total ? Brushes.DarkGreen : Brushes.DarkRed;

        // COLRv1 diagnostic — definitive: ask the (internal) IsColorFont + GetPaintReader on a
        // Segoe UI Emoji GlyphTypeface via reflection. IntPtr.Zero means no IDWriteFontFace7 /
        // no COLR_PAINT_TREE feature level, so we're on the COLRv0 path.
        var v1Probe = ProbeColrV1();
        DiagBanner.Text = v1Probe.Banner;
        DiagBanner.Foreground = v1Probe.V1 ? Brushes.DarkGreen : Brushes.DarkOrange;
        bool v1Likely = v1Probe.V1;

        // Mirror the diagnostic to stderr so it shows up in the log even if the PNG isn't read.
        Console.Error.WriteLine("==== ColorEmojiTest diagnostic ====");
        Console.Error.WriteLine(OsBanner.Text);
        Console.Error.WriteLine(DiagBanner.Text);
        Console.Error.WriteLine(TestResults.Text);
        string colrV1LogPath = Path.Combine(Path.GetTempPath(), "wpfaot-colorv1.log");
        if (File.Exists(colrV1LogPath))
        {
            Console.Error.WriteLine($"COLRv1 walker log: {colrV1LogPath} ({new FileInfo(colrV1LogPath).Length:N0} bytes)");
        }
        else
        {
            Console.Error.WriteLine($"COLRv1 walker log: (not created — diagnostic env var disabled or walker never ran)");
        }
        Console.Error.WriteLine("====================================");

        // Re-render now that diagnostics are populated and save to PNG.
        Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.ApplicationIdle, () =>
        {
            var final = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
            final.Render(this);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(final));
            string outPath = Path.Combine(Path.GetTempPath(), "coloremoji-test.png");
            using var fs = new FileStream(outPath, FileMode.Create, FileAccess.Write);
            encoder.Save(fs);
            Title += $"   →  {pass}/{total} pass, v1-likely={v1Likely}  →  saved {outPath}";
        });
    }

    private void AppendForegroundCheck(StringBuilder sb, RenderTargetBitmap rtb, string label, FrameworkElement element, int expR, int expG, int expB, ref int pass)
    {
        (byte r, byte g, byte b) = SampleAverageColor(rtb, element, sampleSize: 14);
        bool ok = WithinTolerance(r, g, b, (byte)expR, (byte)expG, (byte)expB, tol: 80);
        if (ok) pass++;
        string status = ok ? "PASS" : "FAIL";
        sb.AppendLine($"  [{status}] {label,-12} sampled rgb=({r,3},{g,3},{b,3})  expected≈({expR,3},{expG,3},{expB,3})");
    }

    private (byte R, byte G, byte B) SampleAverageColor(RenderTargetBitmap rtb, FrameworkElement target, int sampleSize)
    {
        var p = target.TransformToAncestor(this).Transform(new Point(target.ActualWidth / 2, target.ActualHeight / 2));
        return SamplePoint(rtb, (int)p.X, (int)p.Y, halfBox: sampleSize);
    }

    private static (byte R, byte G, byte B) SamplePoint(RenderTargetBitmap rtb, int cx, int cy, int halfBox)
    {
        int x0 = Math.Max(0, cx - halfBox);
        int y0 = Math.Max(0, cy - halfBox);
        int x1 = Math.Min(rtb.PixelWidth - 1, cx + halfBox);
        int y1 = Math.Min(rtb.PixelHeight - 1, cy + halfBox);
        int w = x1 - x0 + 1;
        int h = y1 - y0 + 1;
        if (w <= 0 || h <= 0) return (0, 0, 0);

        var px = new byte[w * h * 4];
        rtb.CopyPixels(new Int32Rect(x0, y0, w, h), px, w * 4, 0);

        long sumR = 0, sumG = 0, sumB = 0;
        int n = 0;
        for (int i = 0; i < px.Length; i += 4)
        {
            byte b = px[i], g = px[i + 1], r = px[i + 2], a = px[i + 3];
            if (a < 200) continue;
            if (a > 0 && a < 255)
            {
                r = (byte)Math.Min(255, r * 255 / a);
                g = (byte)Math.Min(255, g * 255 / a);
                b = (byte)Math.Min(255, b * 255 / a);
            }
            if (r > 240 && g > 240 && b > 240) continue;
            sumR += r; sumG += g; sumB += b; n++;
        }
        if (n == 0) return (255, 255, 255);
        return ((byte)(sumR / n), (byte)(sumG / n), (byte)(sumB / n));
    }

    private static bool WithinTolerance(byte r, byte g, byte b, byte er, byte eg, byte eb, int tol)
    {
        return Math.Abs(r - er) <= tol && Math.Abs(g - eg) <= tol && Math.Abs(b - eb) <= tol;
    }

    // PresentationCore's ColorEmojiPerf class is internal, so we reach in via reflection.
    // Both Reset and Snapshot are simple static methods with no parameters.
    private static System.Reflection.MethodInfo? s_perfReset;
    private static System.Reflection.MethodInfo? s_perfSnapshot;
    private static bool s_perfBound;

    private static void BindPerfMethods()
    {
        if (s_perfBound) return;
        s_perfBound = true;
        try
        {
            var asm = typeof(System.Windows.Media.GlyphRun).Assembly;
            var t = asm.GetType("MS.Internal.Text.TextInterface.ColorEmojiPerf");
            s_perfReset = t?.GetMethod("Reset", BindingFlags.Static | BindingFlags.NonPublic);
            s_perfSnapshot = t?.GetMethod("Snapshot", BindingFlags.Static | BindingFlags.NonPublic);
        }
        catch { }
    }

    private static void ResetEmojiPerf()
    {
        BindPerfMethods();
        try { s_perfReset?.Invoke(null, null); } catch { }
    }

    private static string SnapshotEmojiPerf()
    {
        BindPerfMethods();
        try { return s_perfSnapshot?.Invoke(null, null) as string ?? "(perf snapshot unavailable)"; }
        catch (Exception ex) { return $"(perf snapshot failed: {ex.GetType().Name})"; }
    }

    private static void InvalidateVisualSubtree(DependencyObject root)
    {
        if (root is UIElement ui) ui.InvalidateVisual();
        int n = VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < n; i++)
        {
            InvalidateVisualSubtree(VisualTreeHelper.GetChild(root, i));
        }
    }

    // Render a representative batch of emojis into a fresh DrawingVisual. DrawingVisual.RenderOpen
    // returns a RenderDataDrawingContext whose DrawText/DrawGlyphRun calls fire our COLRv1
    // interception synchronously — so this loop genuinely exercises the walker (unlike
    // RenderTargetBitmap.Render which just replays cached MILCMD records).
    private static void RenderEmojiBatch()
    {
        var dv = new DrawingVisual();
        using (var dc = dv.RenderOpen())
        {
            // Use the default Segoe UI typeface — Segoe UI Emoji is picked up via the
            // composite-font fallback, matching the path real text rendering takes.
            var typeface = new Typeface(
                new FontFamily("Segoe UI"),
                FontStyles.Normal,
                FontWeights.Normal,
                FontStretches.Normal);
            DrawTextLine(dc, "Hello 😀 World 🎉 — 🐉 🍎 🌈 🚀 🐶 🌻", typeface, 40, Brushes.Black, new Point(0, 0));
            DrawTextLine(dc, "❤ 💛 💚 💙 💜 🖤 🤍", typeface, 40, Brushes.Black, new Point(0, 60));
            DrawTextLine(dc, "Big: 😀 🎉 🌹 🐶 🌈 ❤", typeface, 120, Brushes.Black, new Point(0, 120));
        }
        // Touching dv.Drawing forces the underlying RenderData to be realized.
        _ = dv.Drawing;
    }

    private static void DrawTextLine(DrawingContext dc, string text, Typeface tf, double size, Brush fg, Point origin)
    {
        var ft = new FormattedText(
            text,
            System.Globalization.CultureInfo.InvariantCulture,
            FlowDirection.LeftToRight,
            tf,
            size,
            fg,
            pixelsPerDip: 1.0);
        dc.DrawText(ft, origin);
    }

    private static (string Banner, bool V1) ProbeColrV1()
    {
        try
        {
            var typeface = new System.Windows.Media.Typeface(
                new System.Windows.Media.FontFamily("Segoe UI Emoji"),
                System.Windows.FontStyles.Normal,
                System.Windows.FontWeights.Normal,
                System.Windows.FontStretches.Normal);
            if (!typeface.TryGetGlyphTypeface(out var gt))
                return ("COLRv1 diagnostic: Segoe UI Emoji not available.", false);

            var t = gt.GetType();
            var isColorProp = t.GetProperty("IsColorFont", BindingFlags.Instance | BindingFlags.NonPublic);
            bool isColor = isColorProp != null && (bool)isColorProp.GetValue(gt)!;

            var paintReaderMethod = t.GetMethod("GetPaintReader", BindingFlags.Instance | BindingFlags.NonPublic);
            IntPtr paintReader = paintReaderMethod == null
                ? IntPtr.Zero
                : (IntPtr)paintReaderMethod.Invoke(gt, null)!;

            string banner;
            bool v1;
            if (paintReader != IntPtr.Zero)
            {
                banner = "COLRv1 diagnostic: ✅ IDWriteFontFace7::CreatePaintReader succeeded — paint-tree path is engaged for Segoe UI Emoji.";
                v1 = true;
            }
            else if (isColor)
            {
                banner = "COLRv1 diagnostic: ⚠ Segoe UI Emoji is a colour font but no COLRv1 paint reader is available (OS likely Win10 / Server 2022 / Win11 < 22H2). Rendering via the COLRv0 layer path.";
                v1 = false;
            }
            else
            {
                banner = "COLRv1 diagnostic: Segoe UI Emoji is not reporting as a colour font.";
                v1 = false;
            }
            return (banner, v1);
        }
        catch (Exception ex)
        {
            return ($"COLRv1 diagnostic: probe failed — {ex.GetType().Name}: {ex.Message}", false);
        }
    }
}
