using CommunityToolkit.Mvvm.ComponentModel;

namespace PrD_Selection.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] private string _greeting = "Welcome to Avalonia!";
}