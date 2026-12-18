using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows;

namespace demRate.LOGIC.Windows
{
    public partial class WindowAddTagVM() : ObservableObject
    {
        // Строка состояния
        [ObservableProperty] private string _statusText = string.Empty;

        // Видимость строки состояния
        [ObservableProperty] private Visibility _statusVisibility = Visibility.Hidden;
        [ObservableProperty] private double _statusOpacity = 0;
        [ObservableProperty] private bool _statusActive;

        // Сохранение тега
        [RelayCommand]
        public async Task SaveNewTag()
        {
            StatusText = "Saved";
            StatusOpacity = 0;
            StatusVisibility = Visibility.Visible;
            StatusActive = true;

            // Длительность анимации
            await Task.Delay(TimeSpan.FromSeconds(1.4));   

            StatusActive = false;
            StatusVisibility = Visibility.Hidden;
        }
    }
}
