using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using VoiceFrameApp.ViewModels;

namespace VoiceFrameApp.Views;

public partial class SettingsWindow : Window
{
    private static readonly FilePickerFileType ImageFileType = new("画像ファイル")
    {
        Patterns = new[] { "*.png", "*.PNG", "*.jpg", "*.jpeg", "*.JPG", "*.JPEG" },
    };

    public SettingsWindow()
    {
        InitializeComponent();
    }

    private async void OnBrowseClosedImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var path = await PickImageAsync();
        if (path is not null && DataContext is SettingsViewModel vm)
            vm.ClosedImagePath = path;
    }

    private async void OnBrowseHalfOpenImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var path = await PickImageAsync();
        if (path is not null && DataContext is SettingsViewModel vm)
            vm.HalfOpenImagePath = path;
    }

    private async void OnBrowseOpenImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var path = await PickImageAsync();
        if (path is not null && DataContext is SettingsViewModel vm)
            vm.OpenImagePath = path;
    }

    private async void OnBrowseBlinkClosedImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var path = await PickImageAsync();
        if (path is not null && DataContext is SettingsViewModel vm)
            vm.BlinkClosedImagePath = path;
    }

    private async void OnBrowseBlinkHalfOpenImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var path = await PickImageAsync();
        if (path is not null && DataContext is SettingsViewModel vm)
            vm.BlinkHalfOpenImagePath = path;
    }

    private async void OnBrowseBlinkOpenImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var path = await PickImageAsync();
        if (path is not null && DataContext is SettingsViewModel vm)
            vm.BlinkOpenImagePath = path;
    }

    private async Task<string?> PickImageAsync()
    {
        var topLevel = TopLevel.GetTopLevel(this)!;
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "画像ファイルを選択",
            AllowMultiple = false,
            FileTypeFilter = new[] { ImageFileType },
        });

        return files.Count > 0 ? files[0].TryGetLocalPath() : null;
    }

    private void OnResetClosedImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm) vm.ClosedImagePath = "";
    }

    private void OnUseDefaultClosedImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm) vm.UseDefaultClosedImage();
    }

    private void OnResetHalfOpenImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm) vm.HalfOpenImagePath = "";
    }

    private void OnUseDefaultHalfOpenImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm) vm.UseDefaultHalfOpenImage();
    }

    private void OnResetOpenImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm) vm.OpenImagePath = "";
    }

    private void OnUseDefaultOpenImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm) vm.UseDefaultOpenImage();
    }

    private void OnResetBlinkClosedImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm) vm.BlinkClosedImagePath = "";
    }

    private void OnUseDefaultBlinkClosedImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm) vm.UseDefaultBlinkClosedImage();
    }

    private void OnResetBlinkHalfOpenImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm) vm.BlinkHalfOpenImagePath = "";
    }

    private void OnUseDefaultBlinkHalfOpenImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm) vm.UseDefaultBlinkHalfOpenImage();
    }

    private void OnResetBlinkOpenImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm) vm.BlinkOpenImagePath = "";
    }

    private void OnUseDefaultBlinkOpenImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm) vm.UseDefaultBlinkOpenImage();
    }

    private void OnSave(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        => Close(true);

    private void OnCancel(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm) vm.RevertThreshold();
        Close(false);
    }
}
