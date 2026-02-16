using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace wpfaot;

public class MainViewModel : INotifyPropertyChanged
{
    private string _title = "WPF Native AOT";

    public string Title
    {
        get => _title;
        set
        {
            _title = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
