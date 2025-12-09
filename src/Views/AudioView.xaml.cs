// ═══════════════════════════════════════════════════════
// AudioView.xaml.cs - v1.0
// ═══════════════════════════════════════════════════════

using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using BilderrahmenAdmin.ViewModels;

namespace BilderrahmenAdmin.Views;

public partial class AudioView : UserControl
{
    private AudioViewModel? _viewModel;
    private readonly DispatcherTimer _positionTimer;

    public AudioView()
    {
        InitializeComponent();
        DataContextChanged += OnDataContextChanged;
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;

        _positionTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(250)
        };
        _positionTimer.Tick += PositionTimer_Tick;
    }

    private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (_viewModel != null)
            _viewModel.PropertyChanged -= ViewModel_PropertyChanged;

        _viewModel = DataContext as AudioViewModel;

        if (_viewModel != null)
            _viewModel.PropertyChanged += ViewModel_PropertyChanged;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (_viewModel?.CurrentTrack != null)
            LoadTrack(_viewModel.CurrentTrack.FullPath);
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        _positionTimer.Stop();
        AudioPlayer.Stop();
    }

    private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(AudioViewModel.CurrentTrack):
                if (_viewModel?.CurrentTrack != null)
                    LoadTrack(_viewModel.CurrentTrack.FullPath);
                break;
            case nameof(AudioViewModel.IsPlaying):
                UpdatePlayState();
                break;
            case nameof(AudioViewModel.Volume):
                UpdateVolume();
                break;
            case nameof(AudioViewModel.Position):
                // Nur setzen wenn nicht vom Timer
                if (!_positionTimer.IsEnabled || Math.Abs(AudioPlayer.Position.TotalSeconds - _viewModel!.Position) > 2)
                    AudioPlayer.Position = TimeSpan.FromSeconds(_viewModel!.Position);
                break;
        }
    }

    private void LoadTrack(string path)
    {
        try
        {
            AudioPlayer.Source = new Uri(path);
            UpdateVolume();
            
            if (_viewModel?.IsPlaying == true)
                AudioPlayer.Play();
        }
        catch (Exception ex)
        {
            Services.LogService.Error("AudioView", $"Track laden fehlgeschlagen: {ex.Message}");
        }
    }

    private void UpdatePlayState()
    {
        if (_viewModel == null) return;

        if (_viewModel.IsPlaying)
        {
            AudioPlayer.Play();
            _positionTimer.Start();
        }
        else
        {
            AudioPlayer.Pause();
            _positionTimer.Stop();
        }
    }

    private void UpdateVolume()
    {
        if (_viewModel != null)
            AudioPlayer.Volume = _viewModel.Volume / 100.0;
    }

    private void PositionTimer_Tick(object? sender, EventArgs e)
    {
        if (_viewModel != null && AudioPlayer.NaturalDuration.HasTimeSpan)
        {
            _viewModel.UpdatePosition(AudioPlayer.Position.TotalSeconds);
        }
    }

    private void AudioPlayer_MediaOpened(object sender, RoutedEventArgs e)
    {
        if (_viewModel != null && AudioPlayer.NaturalDuration.HasTimeSpan)
        {
            _viewModel.Duration = AudioPlayer.NaturalDuration.TimeSpan.TotalSeconds;
        }
    }

    private void AudioPlayer_MediaEnded(object sender, RoutedEventArgs e)
    {
        _viewModel?.OnTrackEnded();
    }
}
