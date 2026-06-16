using Avalonia.Controls;
using VoiceFrameApp.ViewModels;

namespace VoiceFrameApp.View;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel();
    }
}