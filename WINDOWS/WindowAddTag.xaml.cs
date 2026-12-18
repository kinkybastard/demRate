using CommunityToolkit.Mvvm.ComponentModel;
using demRate.LOGIC.Windows;
using System.Windows;

namespace demRate.WINDOWS
{
    [ObservableObject]
    public partial class WindowAddTag : Window
    {
        private readonly WindowAddTagVM windowAddTagVM = new();
        private void ClickCancel(object sender, RoutedEventArgs e) => Close();

        public WindowAddTag()
        {
            InitializeComponent();

            DataContext = windowAddTagVM;
        }
    }
}
