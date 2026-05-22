// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System;
using System.IO;
using System.Text;
using System.Threading;

namespace MS.Internal.Text.TextInterface
{
    /// <summary>
    /// Lightweight diagnostic logger for the COLRv1 paint-tree walker. Disabled unless the
    /// process-wide env var WPFAOT_COLORV1_DEBUG=1 is set; in that case appends to
    /// %TEMP%\wpfaot-colorv1.log. Keeps a per-glyph indent + caps total bytes to avoid
    /// runaway growth.
    /// </summary>
    internal static class ColrV1Diagnostics
    {
        private static readonly bool s_enabled = Environment.GetEnvironmentVariable("WPFAOT_COLORV1_DEBUG") == "1";
        private static readonly string s_path = Path.Combine(Path.GetTempPath(), "wpfaot-colorv1.log");
        private static long s_bytesWritten;
        private const long ByteCap = 2 * 1024 * 1024; // 2 MiB
        private static readonly object s_lock = new object();
        private static bool s_started;

        internal static bool Enabled => s_enabled;

        internal static void Log(string line)
        {
            if (!s_enabled) return;
            if (Interlocked.Read(ref s_bytesWritten) > ByteCap) return;
            lock (s_lock)
            {
                try
                {
                    if (!s_started)
                    {
                        File.WriteAllText(s_path, $"=== wpfaot COLRv1 diagnostics — {DateTime.Now:O} ===\n");
                        s_started = true;
                    }
                    string text = line + "\n";
                    File.AppendAllText(s_path, text);
                    Interlocked.Add(ref s_bytesWritten, Encoding.UTF8.GetByteCount(text));
                }
                catch
                {
                    // best-effort — never let logging crash the renderer.
                }
            }
        }
    }
}
