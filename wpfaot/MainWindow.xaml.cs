using System.Windows;

namespace wpfaot;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        DataContext = new CalculatorViewModel();
        InitializeComponent();
    }
}
