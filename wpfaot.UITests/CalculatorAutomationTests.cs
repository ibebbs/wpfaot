using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Conditions;
using FlaUI.Core.Definitions;
using FlaUI.UIA3;
using System.Diagnostics;

namespace wpfaot.UITests;

/// <summary>
/// Phase 11 / Stage 6: Verify the AOT-published WPF calculator exposes a working
/// UI Automation tree. These tests use FlaUI (UIA3) to interact with the app
/// the same way a screen reader or UI test framework would.
/// </summary>
public class CalculatorAutomationTests : IDisposable
{
    private const string AppPath = @"c:\Source\wpfaot\wpfaot\bin\Release\net10.0-windows\win-x64\publish\wpfaot.exe";
    private readonly UIA3Automation _automation;
    private readonly Application _app;
    private readonly Window _window;

    public CalculatorAutomationTests()
    {
        _automation = new UIA3Automation();
        _app = Application.Launch(AppPath);
        _window = _app.GetMainWindow(_automation, TimeSpan.FromSeconds(10));
        // Give WPF time to fully initialize the automation tree
        Thread.Sleep(2000);
    }

    public void Dispose()
    {
        _app?.Close();
        _automation?.Dispose();
    }

    [Fact]
    public void MainWindow_IsVisible_AndHasCorrectTitle()
    {
        Assert.NotNull(_window);
        Assert.Equal("WPF Calculator", _window.Title);
    }

    [Fact]
    public void AutomationTree_ContainsCalculatorButtons()
    {
        var allElements = _window.FindAllDescendants();
        var info = new List<string>();
        foreach (var e in allElements)
        {
            try
            {
                info.Add($"{e.ControlType}: '{e.Name}'");
            }
            catch (Exception ex)
            {
                try { info.Add($"[{ex.GetType().Name}:{ex.Message.Substring(0,Math.Min(80,ex.Message.Length))}]: '{e.Name}'"); }
                catch (Exception ex2) { info.Add($"[{ex2.GetType().Name}:{ex2.Message.Substring(0,Math.Min(80,ex2.Message.Length))}]"); }
            }
        }

        var buttons = _window.FindAllDescendants(cf => cf.ByControlType(ControlType.Button));
        Assert.True(buttons.Length > 3,
            $"Expected calculator buttons but only found {buttons.Length} buttons. " +
            $"Full tree ({allElements.Length} elements): [{string.Join("; ", info)}]");

        var buttonNames = buttons.Select(b => b.Name).ToList();
        Assert.Contains("7", buttonNames);
        Assert.Contains("+", buttonNames);
        Assert.Contains("=", buttonNames);
        Assert.Contains("C", buttonNames);
    }

    [Fact]
    public void AutomationTree_ButtonsHaveCorrectControlType()
    {
        var button7 = FindButtonByName("7");
        Assert.NotNull(button7);
        Assert.Equal(ControlType.Button, button7.ControlType);
    }

    [Fact]
    public void AutomationTree_OperatorButtonsExist()
    {
        Assert.NotNull(FindButtonByName("+"));
        Assert.NotNull(FindButtonByName("="));
        // The subtract button may use Unicode minus sign (U+2212) or hyphen-minus (U+002D)
        var minus = FindButtonByName("-") ?? FindButtonByName("\u2212");
        Assert.NotNull(minus);
    }

    [Fact]
    public void AutomationTree_HasTextElements()
    {
        var textElements = _window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text));
        Assert.True(textElements.Length > 0, "No Text (TextBlock) elements found in the automation tree");
        var names = textElements.Select(t => t.Name).Where(n => !string.IsNullOrEmpty(n)).ToList();
        Assert.True(names.Count > 0, "Text elements exist but none have a Name property value");
    }

    [Fact]
    public void AutomationTree_ContainsEditControls()
    {
        var edits = _window.FindAllDescendants(cf => cf.ByControlType(ControlType.Edit));
        Assert.True(edits.Length > 0, "No Edit (TextBox) controls found in the automation tree");
    }

    [Fact]
    public void Calculator_Addition_7Plus3Equals10()
    {
        InvokeButton("C");
        InvokeButton("7");
        InvokeButton("+");
        InvokeButton("3");
        InvokeButton("=");
        Thread.Sleep(300);

        Assert.Equal("10", GetDisplayText());
    }

    [Fact]
    public void Calculator_Subtraction_9Minus4Equals5()
    {
        InvokeButton("C");
        InvokeButton("9");
        // Subtract button may use Unicode minus sign (U+2212)
        InvokeButton("-", "\u2212");
        InvokeButton("4");
        InvokeButton("=");
        Thread.Sleep(300);

        Assert.Equal("5", GetDisplayText());
    }

    [Fact]
    public void Calculator_Multiplication_6Times8Equals48()
    {
        InvokeButton("C");
        InvokeButton("6");
        InvokeButton("\u00D7");
        InvokeButton("8");
        InvokeButton("=");
        Thread.Sleep(300);

        Assert.Equal("48", GetDisplayText());
    }

    [Fact]
    public void Memory_SetViaValuePattern_ThenRecallAndAdd()
    {
        // 1. Find the memory TextBox and write "25" via ValuePattern.
        //    This exercises the UIA ValuePattern and the TwoWay binding
        //    from the TextBox back to ViewModel.MemoryValue.
        var memoryBox = _window.FindFirstDescendant(
            cf => cf.ByControlType(ControlType.Edit));
        Assert.NotNull(memoryBox);
        var valuePattern = memoryBox.Patterns.Value;
        Assert.True(valuePattern.IsSupported, "Memory TextBox should support ValuePattern");
        valuePattern.Pattern.SetValue("25");
        Thread.Sleep(300);

        // 2. Verify the TextBox now shows "25" (read back via ValuePattern).
        Assert.Equal("25", valuePattern.Pattern.Value.Value);

        // 3. Clear the calculator and press MR to recall memory into the display.
        //    This confirms the TwoWay binding propagated "25" to the ViewModel.
        InvokeButton("C");
        InvokeButton("MR");
        Thread.Sleep(300);
        Assert.Equal("25", GetDisplayText());

        // 4. Add 17 to the recalled value: 25 + 17 = 42.
        InvokeButton("+");
        InvokeButton("1");
        InvokeButton("7");
        InvokeButton("=");
        Thread.Sleep(300);
        Assert.Equal("42", GetDisplayText());
    }

    private AutomationElement FindButtonByName(string name)
    {
        var cf = new ConditionFactory(new UIA3PropertyLibrary());
        return _window.FindFirstDescendant(cf.ByControlType(ControlType.Button).And(cf.ByName(name)));
    }

    private void InvokeButton(string name, string altName = null)
    {
        var button = FindButtonByName(name) ?? (altName != null ? FindButtonByName(altName) : null);
        Assert.NotNull(button);
        button.AsButton().Invoke();
        Thread.Sleep(100);
    }

    private string GetDisplayText()
    {
        var textElements = _window.FindAllDescendants(cf => cf.ByControlType(ControlType.Text));
        foreach (var elem in textElements)
        {
            var name = elem.Name;
            if (string.IsNullOrEmpty(name))
                continue;
            if (name == "M" || name.Contains("AOT"))
                continue;
            if (double.TryParse(name, out _))
                return name;
        }

        var allNames = string.Join(", ", textElements.Select(t => $"'{t.Name}'"));
        Assert.Fail($"Could not find numeric display. Text elements: [{allNames}]");
        return string.Empty;
    }
}
