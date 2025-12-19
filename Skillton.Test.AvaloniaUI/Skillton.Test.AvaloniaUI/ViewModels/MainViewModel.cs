using CommunityToolkit.Mvvm.ComponentModel;

namespace Skillton.Test.AvaloniaUI.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string _greeting = "Welcome to Avalonia!";
    }
}
