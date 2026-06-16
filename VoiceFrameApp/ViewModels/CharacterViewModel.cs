using System;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using VoiceFrameApp.Models;

namespace VoiceFrameApp.ViewModels;

public partial class CharacterViewModel : ViewModelBase
{
    private readonly CharacterImages _images;

    [ObservableProperty]
    private Bitmap? _currentImage;

    public CharacterViewModel(CharacterImages images)
    {
        this._images = images;
        CurrentImage = LoadBitmap(_images.ClosedImagePath);
    }

    public void SetSpeaking(bool isSpeaking)
    {
        if (isSpeaking)
        {
            SetImagePath(_images.OpenImagePath);
        }
        else
        {

            SetImagePath(_images.ClosedImagePath);
        }
    }

    public void SetImagePath(string path)
    {
        CurrentImage = LoadBitmap(path);
    }

    private static Bitmap LoadBitmap(string path)
    {
        if (path.StartsWith("avares://"))
        {
            using var stream = AssetLoader.Open(new Uri(path));
            return new Bitmap(stream);
        }

        return new Bitmap(path);
    }
}