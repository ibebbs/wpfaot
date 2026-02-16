using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Threading;

namespace wpfaot;

/// <summary>
/// A four-function calculator ViewModel designed to exercise every CompiledBinding scenario:
///   - OneWay dynamic updates  (Display, Expression, CurrentTime)
///   - TwoWay binding          (MemoryValue — editable TextBox)
///   - ICommand / DelegateCommand binding (all buttons)
///   - Timer-driven INPC       (CurrentTime — updates every second)
/// </summary>
public class CalculatorViewModel : INotifyPropertyChanged
{
    // ── Backing fields ──────────────────────────────────────────────
    private string _display = "0";
    private string _expression = "";
    private string _memoryValue = "";
    private string _currentTime = "";

    private double _accumulator;
    private string _pendingOp = "";
    private bool _resetOnNextDigit = true;

    // ── Constructor ─────────────────────────────────────────────────
    public CalculatorViewModel()
    {
        DigitCommand = new DelegateCommand(OnDigit);
        DecimalCommand = new DelegateCommand(_ => OnDecimal());
        OperationCommand = new DelegateCommand(OnOperation);
        EqualsCommand = new DelegateCommand(_ => OnEquals());
        ClearCommand = new DelegateCommand(_ => OnClear());
        BackspaceCommand = new DelegateCommand(_ => OnBackspace());
        NegateCommand = new DelegateCommand(_ => OnNegate());
        MemoryStoreCommand = new DelegateCommand(_ => OnMemoryStore());
        MemoryRecallCommand = new DelegateCommand(_ => OnMemoryRecall());

        // Start a 1-second clock to exercise timer-driven OneWay binding.
        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        timer.Tick += (_, _) => CurrentTime = DateTime.Now.ToString("HH:mm:ss");
        timer.Start();
        CurrentTime = DateTime.Now.ToString("HH:mm:ss");
    }

    // ── Observable properties (OneWay) ──────────────────────────────
    public string Display
    {
        get => _display;
        private set { if (_display != value) { _display = value; OnPropertyChanged(); } }
    }

    public string Expression
    {
        get => _expression;
        private set { if (_expression != value) { _expression = value; OnPropertyChanged(); } }
    }

    public string CurrentTime
    {
        get => _currentTime;
        private set { if (_currentTime != value) { _currentTime = value; OnPropertyChanged(); } }
    }

    // ── Observable property (TwoWay) ────────────────────────────────
    /// <summary>
    /// Memory register that the user can also type into directly (TwoWay binding).
    /// </summary>
    public string MemoryValue
    {
        get => _memoryValue;
        set { if (_memoryValue != value) { _memoryValue = value; OnPropertyChanged(); } }
    }

    // ── Commands (ICommand binding) ─────────────────────────────────
    public DelegateCommand DigitCommand { get; }
    public DelegateCommand DecimalCommand { get; }
    public DelegateCommand OperationCommand { get; }
    public DelegateCommand EqualsCommand { get; }
    public DelegateCommand ClearCommand { get; }
    public DelegateCommand BackspaceCommand { get; }
    public DelegateCommand NegateCommand { get; }
    public DelegateCommand MemoryStoreCommand { get; }
    public DelegateCommand MemoryRecallCommand { get; }

    // ── Command handlers ────────────────────────────────────────────
    private void OnDigit(object? param)
    {
        string digit = param?.ToString() ?? "0";
        if (_resetOnNextDigit)
        {
            Display = digit;
            _resetOnNextDigit = false;
        }
        else
        {
            Display = Display == "0" ? digit : Display + digit;
        }
    }

    private void OnDecimal()
    {
        if (_resetOnNextDigit)
        {
            Display = "0.";
            _resetOnNextDigit = false;
        }
        else if (!Display.Contains('.'))
        {
            Display += ".";
        }
    }

    private void OnOperation(object? param)
    {
        string op = param?.ToString() ?? "+";
        double current = ParseDisplay();

        if (!string.IsNullOrEmpty(_pendingOp) && !_resetOnNextDigit)
        {
            _accumulator = Calculate(_accumulator, current, _pendingOp);
            Display = FormatNumber(_accumulator);
        }
        else
        {
            _accumulator = current;
        }

        _pendingOp = op;
        Expression = $"{FormatNumber(_accumulator)} {op}";
        _resetOnNextDigit = true;
    }

    private void OnEquals()
    {
        if (string.IsNullOrEmpty(_pendingOp))
            return;

        double current = ParseDisplay();
        double result = Calculate(_accumulator, current, _pendingOp);
        Expression = $"{FormatNumber(_accumulator)} {_pendingOp} {FormatNumber(current)} =";
        Display = FormatNumber(result);
        _accumulator = result;
        _pendingOp = "";
        _resetOnNextDigit = true;
    }

    private void OnClear()
    {
        Display = "0";
        Expression = "";
        _accumulator = 0;
        _pendingOp = "";
        _resetOnNextDigit = true;
    }

    private void OnBackspace()
    {
        if (_resetOnNextDigit || Display.Length <= 1 || (Display.Length == 2 && Display[0] == '-'))
        {
            Display = "0";
            _resetOnNextDigit = true;
        }
        else
        {
            Display = Display.Substring(0, Display.Length - 1);
        }
    }

    private void OnNegate()
    {
        if (Display != "0")
        {
            Display = Display.StartsWith("-") ? Display.Substring(1) : "-" + Display;
        }
    }

    private void OnMemoryStore()
    {
        MemoryValue = Display;
    }

    private void OnMemoryRecall()
    {
        if (double.TryParse(MemoryValue, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
        {
            Display = MemoryValue;
            _resetOnNextDigit = true;
        }
    }

    // ── Helpers ──────────────────────────────────────────────────────
    private double ParseDisplay()
    {
        double.TryParse(Display, NumberStyles.Float, CultureInfo.InvariantCulture, out double v);
        return v;
    }

    private static double Calculate(double left, double right, string op)
    {
        return op switch
        {
            "+" => left + right,
            "\u2212" => left - right,   // − (minus sign)
            "\u00D7" => left * right,   // × (multiplication sign)
            "\u00F7" => right != 0 ? left / right : double.NaN,  // ÷ (division sign)
            _ => right,
        };
    }

    private static string FormatNumber(double value)
    {
        if (double.IsNaN(value)) return "Error";
        if (double.IsInfinity(value)) return "Error";
        // Use G15 to avoid floating-point display artifacts.
        return value.ToString("G15", CultureInfo.InvariantCulture);
    }

    // ── INotifyPropertyChanged ──────────────────────────────────────
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
