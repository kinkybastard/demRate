using CommunityToolkit.Mvvm.Input;
using demRate.LOGIC.FrameMedia;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace demRate.FRAMES.FrameMedia
{
    public partial class PageImageViewer : UserControl
    {
        // Команды из VM
        private readonly IRelayCommand _nextImageCommand;
        private readonly IRelayCommand _previousImageCommand;

        // Окно в полный экран и содержимое страницы
        private Window? _fsWindow;
        private FrameworkElement? _pageContent;

        public PageImageViewer(PageImageViewerVM pageImageViewerVM )
        {
            InitializeComponent();

            DataContext = pageImageViewerVM;

            // Ссылки на команды из PageImageViewerVM
            _nextImageCommand = pageImageViewerVM.NextImageCommand;
            _previousImageCommand = pageImageViewerVM.PreviousImageCommand;

            // ПОДПИСКИ
            // Реакция на изменение IsFullscreen в PageImageViewerVM
            pageImageViewerVM.PropertyChanged += PageImageViewerVM_PropertyChanged;

            // Реакция на нажатия ЛКМ и ПКМ, а также боковых кнопок мыши по ImageViewer
            ImageViewer.MouseDown += ImageViewer_MouseDown;

            // Отписываемся, когда уходим из страницы
            Unloaded += PageImageViewer_Unloaded;
        }

        // Нажатие кнопками мыши по ImageViewer
        private void ImageViewer_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Нажатие ЛКМ или XButton1 - предыдущее изображение
            if (e.XButton1 == MouseButtonState.Pressed || e.LeftButton == MouseButtonState.Pressed)
            {
                _previousImageCommand.Execute(null);

                e.Handled = true;
            }
            // Иначе следующее
            else
            {
                _nextImageCommand.Execute(null);

                e.Handled = true;
            }
        }

        // Реакция на обновление свойств PageImageViewerVM
        private void PageImageViewerVM_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(PageImageViewerVM.IsFullscreen)) return;

            // Полный экран
            PageImageViewerVM? viewModel = sender as PageImageViewerVM;

            if (viewModel!.IsFullscreen == true)
            {
                EnterFullscreen();
            }
            else
            {
                ExitFullscreen();
            }
        }

        // Скрытие панели кнопок
        private void HitLayer_MouseEnter(object sender, MouseEventArgs e)
        {
            ButtonsPanel.Visibility = Visibility.Visible;
            ImagesCounter.Visibility = Visibility.Hidden;
        }

        // Видимость панели кнопок
        private void HitLayer_MouseLeave(object sender, MouseEventArgs e)
        {
            ButtonsPanel.Visibility = Visibility.Hidden;
            ImagesCounter.Visibility = Visibility.Visible;
        }

        // Вход в полноэкранный режим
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

        // Отписываемся от событий
        private void PageImageViewer_Unloaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is PageImageViewerVM viewModel)
                viewModel.PropertyChanged -= PageImageViewerVM_PropertyChanged;

            ImageViewer.MouseDown -= ImageViewer_MouseDown;

            ExitFullscreen();

            DataContext = null;
        }
    }
}
