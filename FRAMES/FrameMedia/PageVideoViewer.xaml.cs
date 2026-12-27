using CommunityToolkit.Mvvm.Messaging;
using demRate.LOGIC.FrameMedia;
using demRate.MODELS;
using LibVLCSharp.Shared;
using LibVLCSharp.WPF;
using System.Diagnostics;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;

namespace demRate.FRAMES.FrameMedia
{
    public partial class PageVideoViewer : UserControl
    {
        private readonly PageVideoViewerVM pageVideoViewerVM = new();
        private readonly IMessenger _messenger;
        public LibVLC _libVLC { get; }
        public MediaPlayer _mediaPlayer { get; }
        private string _videoPath = string.Empty;
        public string VideoPath
        {
            get => _videoPath;
            set
            {
                _videoPath = value;
            }
        }

        public PageVideoViewer()
        {
            InitializeComponent();
            
            _messenger = App.Messenger;

            DataContext = pageVideoViewerVM;

            _libVLC = new LibVLC();
            _mediaPlayer = new MediaPlayer(_libVLC);

            // Действия при завершении видео
            _mediaPlayer.EndReached += _mediaPlayer_EndReached;

            // Отслеживание позиции видеовоспроизведения
            _mediaPlayer.PositionChanged += _mediaPlayer_PositionChanged;

            // Отслеживание звука видео
            SliderVolume.ValueChanged += SliderVolume_VolumeChanged;
            _mediaPlayer.Volume = 50;
            SliderVolume.Value = _mediaPlayer.Volume;

            // Отслеживание изменений свойств VM
            pageVideoViewerVM.PropertyChanged += VMPropertyChanged;

            // Действия при загрузке страницы
            Loaded += Page_Loaded;


        }

        private double _currentFps;

        private void Media_ParsedChanged(object? sender, MediaParsedChangedEventArgs e)
        {
            var vt = _mediaPlayer?.Media?.Tracks.FirstOrDefault(t => t.TrackType == TrackType.Video);

            if (vt == null) return;

            double fps;
            if (vt.Value.Data.Video.FrameRateDen > 0)
                fps = vt.Value.Data.Video.FrameRateNum / vt.Value.Data.Video.FrameRateDen; 
            else
                fps = 30;

            _currentFps = fps;
        }


        //
        // Ползунки громкости
        //

        private bool _isVolumeDragging;

        private void SliderVolume_ChangePosition(object sender, DragStartedEventArgs e)
        {
            _isVolumeDragging = true;
        }

        private void SliderVolume_SetPosition(object sender, DragCompletedEventArgs e)
        {
            _isVolumeDragging = false;

            _mediaPlayer.Volume = (int)SliderVolume.Value;
            _savedVolume = _mediaPlayer.Volume;
        }

        private void SliderVolume_VolumeChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_ignoreVolumeSync) return;

            if (_isVolumeDragging)
            {
                _mediaPlayer.Volume = (int)e.NewValue;
            }

            pageVideoViewerVM.IsMuted = (int)e.NewValue == 0;
        }

        //
        // Ползунки воспроизведения
        //

        // Перемещение
        private void SliderDuration_ChangePosition(object sender, DragStartedEventArgs e)
        {
            pageVideoViewerVM.IsPlaying = false;
            _mediaPlayer.SetPause(true);
        }
        // Присваивание
        private void SliderDuration_SetPosition(object sender, DragCompletedEventArgs e)
        {
            pageVideoViewerVM.IsPlaying = true;
            _mediaPlayer.Position = (float)SliderDuration.Value;
        }

        //
        // Синхронизация позиции воспроизведения видео с ползунком
        //

        private void _mediaPlayer_PositionChanged(object? sender, MediaPlayerPositionChangedEventArgs e)
        {
            Dispatcher.Invoke(() => SliderDuration.Value = e.Position);
        }


        // Действия при завершении видео
        private void _mediaPlayer_EndReached(object? sender, EventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                SliderDuration.Value = 0;
                pageVideoViewerVM.IsPlaying = false;
            });
        }



        private void PlayCurrentVideo()
        {
            _mediaPlayer.Media?.Dispose();
            var media = new Media(_libVLC, new Uri(VideoPath));
            media.ParsedChanged += Media_ParsedChanged;
            _mediaPlayer.Media = media;
            _mediaPlayer.Play();
        }



        // Реакция на изменение свойств в PageVideoViewerVM
        private int _savedVolume = 0;
        private bool _ignoreVolumeSync;
        private void VMPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            // Полный экран
            if (e.PropertyName == nameof(PageVideoViewerVM.IsFullscreen))
            {
                if (pageVideoViewerVM.IsFullscreen == true)
                {
                    EnterFullscreen();
                }
                else
                {
                    ExitFullscreen();
                }
            }

            // Старт/пауза
            if (e.PropertyName == nameof(PageVideoViewerVM.IsPlaying))
            {
                if (pageVideoViewerVM.IsPlaying)
                {
                    if (_mediaPlayer.State == VLCState.Ended || _mediaPlayer.State == VLCState.Stopped)
                    {
                        _mediaPlayer.Stop();
                        _mediaPlayer.Media?.Dispose();
                        _mediaPlayer.Media = new Media(_libVLC, new Uri(VideoPath));


                    }
                    _mediaPlayer.Play();
                }
                else
                {
                    _mediaPlayer.SetPause(true);
                }
            }

            // Мут
            if (e.PropertyName == nameof(PageVideoViewerVM.IsMuted))
            {
                _ignoreVolumeSync = true;

                if (pageVideoViewerVM.IsMuted == true)
                {
                    _savedVolume = _mediaPlayer.Volume;
                    _mediaPlayer.Volume = 0;
                    SliderVolume.Value = 0;
                }
                else
                {
                    _mediaPlayer.Volume = _savedVolume;
                    SliderVolume.Value = _savedVolume;
                }

                _ignoreVolumeSync = false;
            }
        }
        
        public void SetVideoPath(string path)
        {
            VideoPath = path;
        }

        public void StopVideo()
        {
            _mediaPlayer.Stop();
            _mediaPlayer.Media?.Dispose();
        }

        private Window _fsWindow;
        private FrameworkElement _pageContent;

        private void EnterFullscreen()
        {
            if (Content is FrameworkElement root)
            {
                _pageContent = root;
                Content = null;
            }

            _fsWindow = new Window
            {
                WindowStyle = WindowStyle.None,
                WindowState = WindowState.Maximized,
                Topmost = true,
                Content = _pageContent,
                DataContext = DataContext
            };

            _fsWindow.Show();
        }

        public void ExitFullscreen()
        {
            if (_fsWindow == null) return;

            var content = (FrameworkElement)_fsWindow.Content;
            _fsWindow.Content = null;
            _fsWindow.Close();
            _fsWindow = null;

            Content = content;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Назначение методов на ползунок в SliderDuration
            Track? trackDuration = SliderDuration.Template.FindName("PART_Track", SliderDuration) as Track;

            if (trackDuration?.Thumb != null)
            {
                trackDuration.Thumb.DragStarted += SliderDuration_ChangePosition;
                trackDuration.Thumb.DragCompleted += SliderDuration_SetPosition;
            }

            // Назначение методов на ползунок в SliderVolume
            Track? trackVolume = SliderVolume.Template.FindName("PART_Track", SliderVolume) as Track;

            if (trackVolume?.Thumb != null)
            {
                trackVolume.Thumb.DragStarted += SliderVolume_ChangePosition;
                trackVolume.Thumb.DragCompleted += SliderVolume_SetPosition;
            }

            if (VideoPath != null)
            {
                VideoView.MediaPlayer = _mediaPlayer;

                _mediaPlayer.Play(new Media(_libVLC, new Uri(VideoPath)));
                PlayCurrentVideo();
            }
        }

        private void LeftChevron_MouseDown(object sender, MouseButtonEventArgs e)
        {   
            // Перемотать на 1 кадр назад
            if (e.ChangedButton == MouseButton.Left)
            {
                _mediaPlayer.SetPause(true);

                double fps = _currentFps;
                if (fps <= 0) fps = 30;

                double durationSec = _mediaPlayer.Length / 1000.0;
                if (durationSec <= 0) return;

                double frameStep = 1.0 / fps / durationSec;

                SliderDuration.Value = Math.Max(0.0, SliderDuration.Value - frameStep);

                _mediaPlayer.Position = (float)SliderDuration.Value;
                pageVideoViewerVM.IsPlaying = false;

                e.Handled = true;
            }
        }

        private void RightChevron_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                // Перемотать на 1 кадр вперед
                if (e.ChangedButton != MouseButton.Left) return;

                _mediaPlayer.SetPause(true);

                double fps = _currentFps;
                if (fps <= 0) fps = 30;

                double durationSec = _mediaPlayer.Length / 1000.0;
                if (durationSec <= 0) return;

                double frameStep = 1.0 / fps / durationSec;

                SliderDuration.Value = Math.Min(1.0, SliderDuration.Value + frameStep);

                _mediaPlayer.Position = (float)SliderDuration.Value;
                pageVideoViewerVM.IsPlaying = false;

                e.Handled = true;
            }
        }

        private void VideViewerExit_Click(object sender, RoutedEventArgs e)
        {
            ExitFullscreen();

            _mediaPlayer.Stop();
            _mediaPlayer.Media?.Dispose();

            _messenger.Send(new ReturnToPageFolderContent());
        }
    }
}
