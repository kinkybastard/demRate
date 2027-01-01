using demRate.LOGIC.FrameMedia;
using LibVLCSharp.Shared;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace demRate.FRAMES.FrameMedia
{
    public partial class PageVideoViewer : UserControl
    {
        // Ядро VLC
        public LibVLC _libVLC = new();

        // Ссылка на медиапроигрыватель
        public MediaPlayer _mediaPlayer;

        // Текущее воспроизводимое видео
        private string VideoPathToPlay;
        public PageVideoViewerVM _pageVideoViewerVM { get; set; }

        public PageVideoViewer(PageVideoViewerVM pageVideoViewerVM)
        {
            InitializeComponent();

            _pageVideoViewerVM = pageVideoViewerVM;

            // _messenger = App.Messenger;

            // Создаем видеоплеер
            _mediaPlayer = new(_libVLC);

            // Присваимваем его VideoViewer
            VideoViewer.MediaPlayer = _mediaPlayer;

            DataContext = pageVideoViewerVM;

            // Подписка на изменения свойств в PageVideoViewerVM
            pageVideoViewerVM.PropertyChanged += PageVideoViewerVM_PropertyChanged;
            VideoPathToPlay = pageVideoViewerVM.CurrentVideoPath;
            
            _mediaPlayer.TimeChanged += MediaPlayer_TimeChanged;
            _mediaPlayer.EndReached += MediaPlayer_EndReached;

            // Подписка на действия с SliderDuration
            SliderDuration.PreviewMouseLeftButtonDown += SliderDuration_MouseLeftButtonDown;
            SliderDuration.PreviewMouseLeftButtonUp += SliderDuration_MouseLeftButtonUp;

            // Подписка на действия с SliderVolume
            SliderVolume.PreviewMouseLeftButtonDown += SliderVolume_PreviewMouseLeftButtonDown;
            SliderVolume.PreviewMouseLeftButtonUp += SliderVolume_PreviewMouseLeftButtonUp;
            SliderVolume.ValueChanged += SliderVolume_ValueChanged;

            // Подписка на кнопки NextButton и PreviousButton
            ButtonNext.PreviewMouseRightButtonDown += ButtonNext_PreviewMouseRightButtonDown;
            ButtonNext.PreviewMouseLeftButtonDown += ButtonNext_PreviewMouseLeftButtonDown;
            ButtonPrevious.PreviewMouseRightButtonDown += ButtonPrevious_PreviewMouseRightButtonDown;
            ButtonPrevious.PreviewMouseLeftButtonDown += ButtonPrevious_PreviewMouseLeftButtonDown;

            // Подписка на нажатие клавиш
            this.KeyDown += PageVideoViewer_KeyDown;

            Loaded += PageVideoViewer_Loaded;
            Unloaded += PageVideoViewer_Unloaded;
        }

        // Нажатие клавиш
        private void PageVideoViewer_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Z)
            {
                GoNextPreviousFrame('-');
            }
            else if (e.Key == Key.C)
            {
                GoNextPreviousFrame('+');
            }
        }

        //
        //
        //

        // Нажатие ПКМ по ButtonNext
        private void ButtonNext_PreviewMouseRightButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            _pageVideoViewerVM.NextVideoCommand.Execute(null);
        }

        // Нажатие ПКМ по ButtonPrevious
        private void ButtonPrevious_PreviewMouseRightButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            _pageVideoViewerVM.PreviousVideoCommand.Execute(null);
        }

        // Нажатие ЛКМ по ButtonNext
        private void ButtonNext_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            GoNextPreviousFrame('+');
        }
       
        // Нажатие ЛКМ по ButtonPrevious
        private void ButtonPrevious_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            GoNextPreviousFrame('-');
        }

        //
        //
        //

        private bool _isDraggingDuration;
        private double _sliderDurationClickValue;


        // SliderDuration отпустили
        private void SliderDuration_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Если это ползунок
            if (_isDraggingDuration)
            {
                // Снимаем видео с паузы
                _mediaPlayer.SetPause(false);
                _pageVideoViewerVM.IsPlaying = true;

                // Назначаем Position видео значение из SliderDuration
                float sliderValue = (float)SliderDuration.Value;
                _mediaPlayer.Position = sliderValue;

                Debug.WriteLine("ОТЖАТ");
                _isDraggingDuration = false;
            }
            // Иначе это слайдер
            else
            {
                SliderDuration.Value = _sliderDurationClickValue;
                _mediaPlayer.Position = (float)(SliderDuration.Value);
            }
        }
        
        // SliderDuration зажат
        private void SliderDuration_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Если это ползунок
            if (e.OriginalSource is FrameworkElement { TemplatedParent: Thumb })
            {
                // Ставим видео на паузу
                _mediaPlayer.SetPause(true);
                _pageVideoViewerVM.IsPlaying = false;

                Debug.WriteLine("ПОЛЗУНОК ЗАЖАТ");
                _isDraggingDuration = true;
            }
            // Иначе это слайдер
            else
            {
                Point clickPosition = e.GetPosition(SliderDuration);

                double sliderWidth = SliderDuration.RenderSize.Width;
                double ratio = Math.Clamp(clickPosition.X / sliderWidth, 0.0, 1.0);

                _sliderDurationClickValue = SliderDuration.Minimum + ratio * (SliderDuration.Maximum - SliderDuration.Minimum);
            }
        }

        private bool _ignoreVolumeSync;
        private bool _isDraggingVolume;
        private double _sliderVolumeClickValue;
        private int _savedVolume;

        // SliderVolume отпустили
        private void SliderVolume_PreviewMouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            //// _savedVolume = _mediaPlayer.Volume;

            //// Если это ползунок
            //if (_isDraggingVolume)
            //{
            //    // Назначаем Position видео значение из SliderVolume
            //    int sliderValue = (int)SliderVolume.Value;
            //    _mediaPlayer.Volume = sliderValue;

            //    _isDraggingVolume = false;

            //}
            //// Иначе это слайдер
            //else
            //{
            //    SliderVolume.Value = _sliderVolumeClickValue;
            //    _mediaPlayer.Volume = (int)(SliderVolume.Value);

            //}
        }

        // SliderVolume зажат
        private void SliderVolume_PreviewMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            //_savedVolume = _mediaPlayer.Volume;
            // Если это ползунок
            if (e.OriginalSource is FrameworkElement { TemplatedParent: Thumb })
            {
                _isDraggingVolume = true;
            }
            //// Иначе это слайдер
            else
            {
                Point clickPosition = e.GetPosition(SliderVolume);

                double sliderWidth = SliderVolume.RenderSize.Width;
                double ratio = Math.Clamp(clickPosition.X / sliderWidth, 0.0, 1.0);

                _sliderVolumeClickValue = SliderVolume.Minimum + ratio * (SliderVolume.Maximum - SliderVolume.Minimum);

                SliderVolume.Value = _sliderVolumeClickValue;
                _mediaPlayer.Volume = (int)(SliderVolume.Value);
            }
        }

        private void SliderVolume_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_ignoreVolumeSync) return;

            if (_isDraggingVolume)
            {
                _mediaPlayer.Volume = (int)e.NewValue;
            }

            if ((int)e.NewValue == 0)
            {
                _pageVideoViewerVM.IsMuted = true;
            }
            else
            {
                _pageVideoViewerVM.IsMuted = false;
            }
        }

        //
        //
        //

        // Реакция на изменения свойств в PageVideoViewerVM
        private void PageVideoViewerVM_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            // Ссылка на PageVideoViewerVM
            PageVideoViewerVM viewModel = sender as PageVideoViewerVM;

            if (e.PropertyName == nameof(PageVideoViewerVM.IsMuted))
            {
                _ignoreVolumeSync = true;

                if (viewModel.IsMuted)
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

            if (e.PropertyName == nameof(PageVideoViewerVM.IsFullscreen))
            {
                if (viewModel.IsFullscreen)
                {
                    EnterFullscreen();
                }
                else
                {
                    ExitFullscreen();
                }
            }

            if (e.PropertyName == nameof(PageVideoViewerVM.CurrentVideoPath))
            {
                VideoPathToPlay = viewModel!.CurrentVideoPath;

                ClearMediaPlayerAndPlay(VideoPathToPlay);

                // Меняем иконку
                viewModel.IsPlaying = true;
            }

            if (e.PropertyName == nameof(PageVideoViewerVM.IsPlaying))
            {
                if (viewModel.IsPlaying == true)
                {
                    _mediaPlayer.SetPause(false);
                }
                else
                {
                    _mediaPlayer.SetPause(true);
                }
            }
        }

        // Очистка _mediaPlayer и воспроизведение нового видео
        private async Task ClearMediaPlayerAndPlay(string videoPath)
        {
            if (_mediaPlayer.Media != null)
                await Task.Run(() => _mediaPlayer.Media.Dispose());

            if (_mediaPlayer.Media != null)
                await Task.Run(() => _mediaPlayer.Stop());

            _mediaPlayer.Media = new(_libVLC, videoPath);
            _mediaPlayer.Play();

            _pageVideoViewerVM.IsPlaying = true;
        }

        // Получение FPS текущего видео
        private double _currentVideoFPS;

        private void GetCurrentVideoFPS(string currentVideoPath)
        {
            MediaTrack? videoTrack = _mediaPlayer?.Media?.Tracks.FirstOrDefault(t => t.TrackType == TrackType.Video);

            if (videoTrack == null) return;

            double fps;
            if (videoTrack.Value.Data.Video.FrameRateDen > 0)
            {
                fps = (double)videoTrack.Value.Data.Video.FrameRateNum / videoTrack.Value.Data.Video.FrameRateDen;
            }
            else
            {
                // Стандартное значение, если ФПС видео неизвестен
                fps = 30;
            }

            _currentVideoFPS = fps;
        }

        private void GoNextPreviousFrame(char direction)
        {
            _mediaPlayer.SetPause(true);
            _pageVideoViewerVM.IsPlaying = false;

            if (direction == '+')
            {
                SliderDuration.Value += 0.1 / _currentVideoFPS;
            }
            else
            {
                SliderDuration.Value -= 0.1 / _currentVideoFPS;
            }

            _mediaPlayer.Position = (float)SliderDuration.Value;
        }

        //
        //
        // 

        // Вход в полноэкранный режим

        private Window? _fsWindow;
        private FrameworkElement? _pageContent;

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

        // Выход из полноэкранного режима
        public void ExitFullscreen()
        {
            if (_fsWindow == null) return;

            var content = (FrameworkElement)_fsWindow.Content;
            _fsWindow.Content = null;
            _fsWindow.Close();
            _fsWindow = null;

            Content = content;
        }

        //
        //
        // 

        // Действия, когда видео закончится
        private async void MediaPlayer_EndReached(object? sender, EventArgs e)
        {
            // Пересоздаем текущее видео
            await ClearMediaPlayerAndPlay(VideoPathToPlay);

            // После этого ставим на паузу, слайдер на минимальное значение
            Dispatcher.Invoke(() =>
            {
                _mediaPlayer.SetPause(true);
                SliderDuration.Value = SliderDuration.Minimum;
                _pageVideoViewerVM.IsPlaying = false;
            });
        }

        // Движок загрузил информацию о видео
        private void Media_ParsedChanged(object? sender, MediaParsedChangedEventArgs e)
        {
            GetCurrentVideoFPS(VideoPathToPlay);
        }

        // Синхронизация пройденного времени в видео с ползунком SliderDuration
        private void MediaPlayer_TimeChanged(object? sender, MediaPlayerTimeChangedEventArgs e)
        {
            Dispatcher.Invoke(() => SliderDuration.Value = _mediaPlayer.Position);
        }

        //
        //
        // 

        // Включение полученного из VM видео
        private void PageVideoViewer_Loaded(object sender, RoutedEventArgs e)
        {
            // Получаем медиа
            ClearMediaPlayerAndPlay(VideoPathToPlay);

            // Ожидаем конец сбора информации по видео
            _mediaPlayer.Media.ParsedChanged += Media_ParsedChanged;

            _mediaPlayer.Volume = 50;
            SliderVolume.Value = 50;

            // Фокусируеся на окне для работы PageVideoViewer_KeyDown
            this.Focus();
        }
        
        // Отписка от событий при выходе из страницы
        private void PageVideoViewer_Unloaded(object sender, RoutedEventArgs e)
        {
            _mediaPlayer.TimeChanged -= MediaPlayer_TimeChanged;
            _mediaPlayer.EndReached -= MediaPlayer_EndReached;

            SliderDuration.PreviewMouseLeftButtonDown -= SliderDuration_MouseLeftButtonDown;
            SliderDuration.PreviewMouseLeftButtonUp -= SliderDuration_MouseLeftButtonUp;

            SliderVolume.PreviewMouseLeftButtonDown -= SliderVolume_PreviewMouseLeftButtonDown;
            SliderVolume.PreviewMouseLeftButtonUp -= SliderVolume_PreviewMouseLeftButtonUp;
            SliderVolume.ValueChanged -= SliderVolume_ValueChanged;

            ButtonNext.PreviewMouseRightButtonDown -= ButtonNext_PreviewMouseRightButtonDown;
            ButtonNext.PreviewMouseLeftButtonDown -= ButtonNext_PreviewMouseLeftButtonDown;
            ButtonPrevious.PreviewMouseRightButtonDown -= ButtonPrevious_PreviewMouseRightButtonDown;
            ButtonPrevious.PreviewMouseLeftButtonDown -= ButtonPrevious_PreviewMouseLeftButtonDown;

            ExitFullscreen();

            Loaded -= PageVideoViewer_Loaded;
            Unloaded -= PageVideoViewer_Unloaded;

            _mediaPlayer.Stop();
            _mediaPlayer.Dispose();
            _mediaPlayer = null!;

            _libVLC.Dispose(); 
            _libVLC = null!;

            if (DataContext is PageVideoViewerVM viewModel)
                viewModel.PropertyChanged -= PageVideoViewerVM_PropertyChanged;

            DataContext = null;
        }
    }
}
