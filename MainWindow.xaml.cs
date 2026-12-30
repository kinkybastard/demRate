using CommunityToolkit.Mvvm.Messaging;
using demRate.FRAMES.FrameInfo;
using demRate.FRAMES.FrameMedia;
using demRate.LOGIC.FrameInfo;
using demRate.LOGIC.FrameMedia;
using demRate.MODELS;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace demRate
{
    public partial class MainWindow : Window
    {
        private readonly TagService tagService = new();

        private static readonly HashSet<string> ImagesExtensions =
        [
            ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".webp"
        ];

        private static readonly HashSet<string> VideosExtensions =
        [
            ".mp4", ".mkv", ".avi", ".mov", ".webm", ".flv", ".wmv", ".mpg", ".mpeg", ".ts"

        ];

        private static readonly HashSet<string> AudioExtensions =
        [
            ".mp3", ".flac", ".aac", ".ac3", ".m4a", ".ogg", ".opus", ".wav", ".wma"
        ];


        private readonly PageAboutFolder pageAboutFolder;
        private readonly PageAboutFile pageAboutFile;
        private readonly PageFolderContent pageFolderContent = new();
        private readonly PageVideoViewer pageVideoViewer = new();

        private string _fileName = string.Empty;
        public string FileName
        {
            get => _fileName;
            set
            {
                _fileName = value;
                OnFileNameChanged(value);
            }
        }

        public List<string> PathsList = [];

        public MainWindow()
        {
            InitializeComponent();

            tagService.Load();

            var folderVM = new PageAboutFolderVM(tagService);
            var fileVM = new PageAboutFileVM(tagService);

            pageAboutFolder = new PageAboutFolder(folderVM);
            pageAboutFile = new PageAboutFile(fileVM);

            // Принимаем список медиа
            App.Messenger.Register<MainWindow, PathsListMessage, string>(this, "PageFolderContent", (r, m) => r.PathsList = m.Value);

            // Принимаем название выбранного пользователем файла
            App.Messenger.Register<MainWindow, FileNameMessage, string>(this, "PageFolderContent", (r, m) => r.FileName = m.Value);

            // Принимаем сообщение о выходе из PageVideoViewer
            App.Messenger.Register<MainWindow, ReturnToPageFolderContent>(this, (r, m) => r.BackToFolderContent());

            LeftMenu.Content = pageAboutFolder;
            RightMenu.Content = pageFolderContent;

            // Отслеживание изменения ширины всего окна
            SizeChanged += OnWindowSizeChanged;
        }

        // Изменение иконки MaxMin при изменении окна
        private void OnWindowSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (e.WidthChanged)
            {
                if (this.WindowState == WindowState.Maximized)
                {
                    BOR_App.BorderThickness = new Thickness(7.5);
                    LAB_MaxMin.Content = "❐";
                }
                else
                {
                    BOR_App.BorderThickness = new Thickness(0.7);  // лучше 0.7
                    LAB_MaxMin.Content = "☐";
                }
            }
        }

        // Максимизировать или привести размер приложение в нормальное состояние
        private void MouseLeftButtonDown_Maximize(object sender, MouseButtonEventArgs e)
        {
            if (this.WindowState == WindowState.Maximized)
            {
                SystemCommands.RestoreWindow(this);
            }
            else SystemCommands.MaximizeWindow(this);
        }

        // Свернуть приложение
        private void MouseLeftButtonDown_Minimize(object sender, MouseButtonEventArgs e) => SystemCommands.MinimizeWindow(this);

        // Закрыть приложение
        private void MouseLeftButtonDown_Close(object sender, MouseButtonEventArgs e) => SystemCommands.CloseWindow(this);

        // Наведение на кнопку
        private void MouseEnter_Header(object sender, MouseEventArgs e)
        {
            Border border = (Border)sender;

            if (border.Name == "BUT_Close")
            {
                border.Background = new BrushConverter().ConvertFrom("#8D0000") as Brush ?? Brushes.Transparent;
            }
            else
            {
                border.Background = new BrushConverter().ConvertFrom("#2C1C2C") as Brush ?? Brushes.Transparent;
                border.Opacity = 0.7;
            }
        }

        // Покидание кнопки
        private void MouseLeave_Header(object sender, MouseEventArgs e)
        {
            Border border = (Border)sender;

            border.Background = new BrushConverter().ConvertFrom("#2C2C2C") as Brush ?? Brushes.Transparent;
            border.Opacity = 1;
        }

        // Назначение кнопок мыши XButton1 и XButton2
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.XButton1 != MouseButtonState.Pressed && e.XButton2 != MouseButtonState.Pressed)
                return;

            if (RightMenu.Content is PageFolderContent folderPage && folderPage.DataContext is PageFolderContentVM folderVM)
            {
                if (e.XButton1 == MouseButtonState.Pressed)
                {
                    folderVM.NavigateBackCommand.Execute(null);
                }
                else
                {
                    folderVM.NavigateForwardCommand.Execute(null);
                }
            }
            else if (RightMenu.Content is PageVideoViewer)
            {
                if (e.XButton1 == MouseButtonState.Pressed)
                {
                    BackToFolderContent();
                }
            }
            else if (RightMenu.Content is PageImageViewer)
            {
                if (e.XButton1 == MouseButtonState.Pressed)
                {
                    BackToFolderContent();
                }
            }
        }

        private readonly PageImageViewerVM _pageImageViewerVM = new();

        // Открытие окна воспроизведения
        private void OnFileNameChanged(string value)
        {
            if (RightMenu.Content is PageVideoViewer) return;

            FileInfo fileInfo = new(value);

            // Открываем файл в соответствующем окне для воспроизведения
            if (ImagesExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
            {
                // Передаем в VM 
                _pageImageViewerVM.CurrentImagePath = value;
                _pageImageViewerVM.ImagesPaths = PathsList;

                RightMenu.Content = new PageImageViewer(_pageImageViewerVM);
            }
            if (VideosExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
            {
                pageVideoViewer.SetVideoPath(value, PathsList);

                RightMenu.Content = pageVideoViewer;
            }

            LeftMenu.Content = pageAboutFile;

        }

        // Возврат в окно просмотра содержимого папок (PageFolderContent)
        private void BackToFolderContent()
        {
            if (RightMenu.Content is PageFolderContent) return;

            if (RightMenu.Content is PageVideoViewer)
            {
                pageVideoViewer.StopVideo();
                pageVideoViewer._mediaPlayer.Stop();
                pageVideoViewer._mediaPlayer.Media?.Dispose();
                pageVideoViewer.ExitFullscreen();

                LeftMenu.Content = pageAboutFolder;
                RightMenu.Content = pageFolderContent;
            }

            if (RightMenu.Content is PageImageViewer)
            {
                LeftMenu.Content = pageAboutFolder;
                RightMenu.Content = pageFolderContent;
            }
        }
    }
}
