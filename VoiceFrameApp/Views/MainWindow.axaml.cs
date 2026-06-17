using Avalonia.Controls;
using Avalonia.Interactivity;
using VoiceFrameApp.ViewModels;

namespace VoiceFrameApp.View;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }

    private async void OnOpenSettings(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainWindowViewModel vm)
            await vm.OpenSettings(this);
    }
}
