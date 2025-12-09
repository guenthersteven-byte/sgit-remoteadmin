// ═══════════════════════════════════════════════════════
// PlayerView.xaml.cs - v1.1
// ═══════════════════════════════════════════════════════

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using BilderrahmenAdmin.ViewModels;

namespace BilderrahmenAdmin.Views;

public partial class PlayerView : UserControl
{
    private PlayerViewModel? _viewModel;
    private bool _isFrontVisible = true;
    private readonly Duration _fadeDuration = new(TimeSpan.FromMilliseconds(500));

    public PlayerView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (_viewModel != null)
            _viewModel.PropertyChanged -= ViewModel_PropertyChanged;

        _viewModel = DataContext as PlayerViewModel;

        if (_viewModel != null)
            _viewModel.PropertyChanged += ViewModel_PropertyChanged;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        // Initiales Bild laden
        if (_viewModel?.CurrentMedia != null)
            OnMediaChanged();
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        VideoDisplay.Stop();
    }

    private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(PlayerViewModel.CurrentMedia):
                OnMediaChanged();
                break;
            case nameof(PlayerViewModel.SoundEnabled):
                UpdateVideoMute();
                break;
            case nameof(PlayerViewModel.IsPlaying):
                UpdateVideoPlayState();
                break;
        }
    }

    private void OnMediaChanged()
    {
        if (_viewModel?.CurrentMedia == null) return;

        if (_viewModel.CurrentMedia.IsImage)
        {
            // Video verstecken, Bilder zeigen
            VideoDisplay.Visibility = Visibility.Collapsed;
            VideoDisplay.Stop();
            ImageFront.Visibility = Visibility.Visible;
            ImageBack.Visibility = Visibility.Visible;
            
            CrossfadeToImage(_viewModel.CurrentMedia.FullPath);
        }
        else if (_viewModel.CurrentMedia.IsVideo)
        {
            // Bilder verstecken, Video zeigen
            ImageFront.Visibility = Visibility.Collapsed;
            ImageBack.Visibility = Visibility.Collapsed;
            VideoDisplay.Visibility = Visibility.Visible;
            
            PlayVideo(_viewModel.CurrentMedia.FullPath);
        }
    }

    /// <summary>
    /// Crossfade-Animation für Bilder
    /// </summary>
    private void CrossfadeToImage(string imagePath)
    {
        try
        {
            var newImage = new BitmapImage();
            newImage.BeginInit();
            newImage.UriSource = new Uri(imagePath);
            newImage.CacheOption = BitmapCacheOption.OnLoad;
            newImage.EndInit();

            if (_isFrontVisible)
            {
                // Neues Bild auf Back laden, dann crossfade
                ImageBack.Source = newImage;
                ImageBack.Opacity = 0;
                
                var fadeInBack = new DoubleAnimation(0, 1, _fadeDuration);
                var fadeOutFront = new DoubleAnimation(1, 0, _fadeDuration);
                
                fadeInBack.Completed += (s, e) =>
                {
                    ImageFront.Source = newImage;
                    ImageFront.Opacity = 1;
                    ImageBack.Opacity = 0;
                    _isFrontVisible = true;
                };

                _isFrontVisible = false;
                ImageBack.BeginAnimation(OpacityProperty, fadeInBack);
                ImageFront.BeginAnimation(OpacityProperty, fadeOutFront);
            }
            else
            {
                // Neues Bild auf Front laden, dann crossfade
                ImageFront.Source = newImage;
                ImageFront.Opacity = 0;
                
                var fadeInFront = new DoubleAnimation(0, 1, _fadeDuration);
                var fadeOutBack = new DoubleAnimation(1, 0, _fadeDuration);
                
                fadeInFront.Completed += (s, e) =>
                {
                    ImageBack.Source = newImage;
                    ImageBack.Opacity = 1;
                    ImageFront.Opacity = 0;
                    _isFrontVisible = false;
                };

                _isFrontVisible = true;
                ImageFront.BeginAnimation(OpacityProperty, fadeInFront);
                ImageBack.BeginAnimation(OpacityProperty, fadeOutBack);
            }
        }
        catch (Exception ex)
        {
            // Fallback: Direktes Setzen ohne Animation
            Services.LogService.Error("PlayerView", $"Crossfade Fehler: {ex.Message}");
            try
            {
                ImageFront.Source = new BitmapImage(new Uri(imagePath));
                ImageFront.Opacity = 1;
            }
            catch { }
        }
    }

    /// <summary>
    /// Video abspielen
    /// </summary>
    private void PlayVideo(string videoPath)
    {
        try
        {
            VideoDisplay.Source = new Uri(videoPath);
            UpdateVideoMute();
            VideoDisplay.Play();
        }
        catch (Exception ex)
        {
            Services.LogService.Error("PlayerView", $"Video Fehler: {ex.Message}");
        }
    }

    private void UpdateVideoMute()
    {
        if (_viewModel != null)
            VideoDisplay.IsMuted = !_viewModel.SoundEnabled;
    }

    private void UpdateVideoPlayState()
    {
        if (_viewModel?.CurrentMedia?.IsVideo != true) return;

        if (_viewModel.IsPlaying)
            VideoDisplay.Play();
        else
            VideoDisplay.Pause();
    }

    /// <summary>
    /// Video beendet - nächstes Medium
    /// </summary>
    private void VideoDisplay_MediaEnded(object sender, RoutedEventArgs e)
    {
        _viewModel?.NextMediaCommand.Execute(null);
    }

    /// <summary>
    /// Video geladen
    /// </summary>
    private void VideoDisplay_MediaOpened(object sender, RoutedEventArgs e)
    {
        _viewModel?.PauseTimerForVideo();
    }
}
