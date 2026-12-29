using AvaloniaApp.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Avalonia.ViewModels;

public partial class MainViewModel : ViewModelBase
{
  [ObservableProperty]
  private object? _currentPage;

  [RelayCommand]
  private void CreateNewChart()
  {
    CurrentPage = new NewChartView();
  }

  [RelayCommand]
  private void GoBack()
  {
    CurrentPage = null;
  }
}
