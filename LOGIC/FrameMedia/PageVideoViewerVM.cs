using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using demRate.MODELS;
using System.Windows.Media;

namespace demRate.LOGIC.FrameMedia
{
    public partial class PageVideoViewerVM : ObservableObject
    {
        private readonly IMessenger _messenger;

        // Ресурсы иконок
        private readonly DrawingImage _playIcon = new(new GeometryDrawing
        {
            Geometry = Geometry.Parse("F1 M16,16z M0,0z M10.804,8L5,4.633 5,11.367z M11.596,7.304A0.802,0.802,0,0,1,11.596,8.696L5.233,12.388C4.713,12.69,4,12.345,4,11.692L4,4.308C4,3.655,4.713,3.31,5.233,3.612z"),
            Brush = new SolidColorBrush(Colors.White)
        });

        private readonly DrawingImage _pauseIcon = new(new GeometryDrawing
        {
            Geometry = Geometry.Parse("F1 M16,16z M0,0z M6,3.5A0.5,0.5,0,0,1,6.5,4L6.5,12A0.5,0.5,0,0,1,5.5,12L5.5,4A0.5,0.5,0,0,1,6,3.5 M10,3.5A0.5,0.5,0,0,1,10.5,4L10.5,12A0.5,0.5,0,0,1,9.5,12L9.5,4A0.5,0.5,0,0,1,10,3.5"),
            Brush = new SolidColorBrush(Colors.White)
        });

        private readonly DrawingImage _volumeOnIcon = new(new GeometryDrawing
        {
            Geometry = Geometry.Parse("F1 M16,16z M0,0z M9,4A0.5,0.5,0,0,0,8.188,3.61L5.825,5.5 3.5,5.5A0.5,0.5,0,0,0,3,6L3,10A0.5,0.5,0,0,0,3.5,10.5L5.825,10.5 8.188,12.39A0.5,0.5,0,0,0,9,12z M6.312,6.39L8,5.04 8,10.96 6.312,9.61A0.5,0.5,0,0,0,6,9.5L4,9.5 4,6.5 6,6.5A0.5,0.5,0,0,0,6.312,6.39 M12.025,8A4.5,4.5,0,0,1,10.707,11.182L10,10.475A3.5,3.5,0,0,0,11.025,8A3.5,3.5,0,0,0,10,5.525L10.707,4.818A4.5,4.5,0,0,1,12.025,8"),
            Brush = new SolidColorBrush(Colors.White)
        });

        private readonly DrawingImage _volumeMuteIcon = new(new GeometryDrawing
        {
            Geometry = Geometry.Parse("F1 M16,16z M0,0z M6.717,3.55A0.5,0.5,0,0,1,7,4L7,12A0.5,0.5,0,0,1,6.188,12.39L3.825,10.5 1.5,10.5A0.5,0.5,0,0,1,1,10L1,6A0.5,0.5,0,0,1,1.5,5.5L3.825,5.5 6.188,3.61A0.5,0.5,0,0,1,6.717,3.55 M6,5.04L4.312,6.39A0.5,0.5,0,0,1,4,6.5L2,6.5 2,9.5 4,9.5A0.5,0.5,0,0,1,4.312,9.61L6,10.96z M13.854,5.646A0.5,0.5,0,0,1,13.854,6.354L12.207,8 13.854,9.646A0.5,0.5,0,0,1,13.146,10.354L11.5,8.707 9.854,10.354A0.5,0.5,0,0,1,9.146,9.646L10.793,8 9.146,6.354A0.5,0.5,0,1,1,9.854,5.646L11.5,7.293 13.146,5.646A0.5,0.5,0,0,1,13.854,5.646"),
            Brush = new SolidColorBrush(Colors.White)
        });

        // Состояния видео

        [ObservableProperty]
        private List<string> _videosPaths;

        [ObservableProperty]
        private string _currentVideoPath;

        [ObservableProperty]
        private int _currentPathIndex;

        public int TotalVideosCount { get; set; }

        // Состояния проигрывателя

        [ObservableProperty]
        private bool _isPlaying = true;

        [ObservableProperty]
        private bool _isFullscreen = false;

        [ObservableProperty]
        private bool _isMuted = false;

        [ObservableProperty]
        private string _remainingTime;

        // Иконки

        [ObservableProperty]
        private DrawingImage _playPauseIcon;

        [ObservableProperty]
        private DrawingImage _volumeOnMuteIcon;


        public PageVideoViewerVM()
        {
            PlayPauseIcon = _pauseIcon;
            VolumeOnMuteIcon = _volumeOnIcon;

            _messenger = App.Messenger;
        }


        [RelayCommand]
        private void NextVideo()
        {
            if (CurrentPathIndex < TotalVideosCount)
            {
                CurrentPathIndex++;
                CurrentVideoPath = VideosPaths[CurrentPathIndex - 1];
            }
        }

        [RelayCommand]
        private void PreviousVideo()
        {
            if (CurrentPathIndex > 1)
            {
                CurrentPathIndex--;
                CurrentVideoPath = VideosPaths[CurrentPathIndex - 1];
            }
        }

        [RelayCommand]
        private void PlayStop()
        {
            if (IsPlaying == false)
            {
                IsPlaying = true;
            }
            else
            {
                IsPlaying = false;
            }
        }

        [RelayCommand]
        private void ToggleFullscreen()
        {
            if (IsFullscreen == false)
            {
                IsFullscreen = true;
            }
            else
            {
                IsFullscreen = false;
            }
        }

        [RelayCommand]
        private void MuteVolume()
        {
            if (IsMuted == false)
            {
                IsMuted = true;
            }
            else
            {
                IsMuted = false;
            }
        }

        [RelayCommand]
        private void Exit()
        {
            _messenger.Send(new ReturnToPageFolderContent());
        }

        partial void OnVideosPathsChanged(List<string> value)
        {
            TotalVideosCount = value.Count;
            CurrentPathIndex = value.FindIndex(x => x == _currentVideoPath) + 1;
        }

        partial void OnIsPlayingChanged(bool oldValue, bool newValue) 
        { 
            PlayPauseIcon = newValue ? _pauseIcon : _playIcon; 
        }

        partial void OnIsMutedChanged(bool oldValue, bool newValue)
        {
            VolumeOnMuteIcon = newValue ? _volumeMuteIcon : _volumeOnIcon;
        }

        partial void OnCurrentVideoPathChanged(string value) 
        { 
            _messenger.Send(new FileNameMessage(value), "PageAboutFile"); 
        }
    }
}
