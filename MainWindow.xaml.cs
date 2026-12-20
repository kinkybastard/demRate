using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

using demRate.FRAMES.FrameInfo;
using demRate.FRAMES.FrameMedia;

namespace demRate
{
    public partial class MainWindow : Window
    {
        private readonly PageAboutFolder pageAboutFolder = new();
        private readonly PageFolderContent pageFolderContent = new();

        public MainWindow()
        {
            InitializeComponent();

            LeftMenu.Navigate(pageAboutFolder);
            RightMenu.Navigate(pageFolderContent);

            // Отслеживание изменения ширины всего окна
            this.SizeChanged += OnWindowSizeChanged;

            // Изменение иконки MaxMin при изменении окна
            void OnWindowSizeChanged(object sender, SizeChangedEventArgs e)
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

    }
}
