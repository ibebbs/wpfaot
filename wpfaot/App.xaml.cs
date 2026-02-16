using System.IO;
using System.Windows;

namespace wpfaot;

public partial class App : Application
{
    private static void Log(string message)
    {
        try
        {
            var path = Path.Combine(Path.GetTempPath(), "wpfaot-startup.log");
            File.AppendAllText(path, $"{DateTime.UtcNow:O} {message}{Environment.NewLine}");
        }
        catch { /* ignore */ }
    }

    public App()
    {
        // Ensure XAML root types are not trimmed in Native AOT (BAML resolves them via Type.GetType).
        PreserveXamlRootTypesForAot();
        Log("App constructor");
    }

    private static void PreserveXamlRootTypesForAot()
    {
        _ = typeof(MainWindow);
        _ = typeof(App);
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        Log("OnStartup begin");

        // Global exception handler to capture full exception details (including inner exceptions).
        DispatcherUnhandledException += (_, args) =>
        {
            Log($"UNHANDLED: {args.Exception}");
            if (args.Exception.InnerException != null)
                Log($"INNER: {args.Exception.InnerException}");
            args.Handled = false; // Let the app crash so we see the log
        };
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            Log($"DOMAIN UNHANDLED: {args.ExceptionObject}");
        };

        base.OnStartup(e);
        Log("OnStartup end");
    }
}
