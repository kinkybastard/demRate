using CommunityToolkit.Mvvm.ComponentModel;
using demRate.LOGIC.Windows;
using demRate.MODELS;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;

namespace demRate.WINDOWS
{
    [ObservableObject]
    public partial class WindowAddTag : Window
    {
        private void ClickCancel(object sender, RoutedEventArgs e) => Close();

        public WindowAddTag(ObservableCollection<Tag> tagList)
        {
            InitializeComponent();

            DataContext = new WindowAddTagVM(tagList);
        }
    }
}
