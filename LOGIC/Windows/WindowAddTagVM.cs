using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using demRate.MODELS;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;

namespace demRate.LOGIC.Windows
{
    public partial class WindowAddTagVM : ObservableObject
    {
        ObservableCollection<Tag> _tagList { get; }
        public WindowAddTagVM(ObservableCollection<Tag> tagList)
        {
            _tagList = tagList;
        }

        // Строка состояния
        [ObservableProperty] private string _statusText = string.Empty;

        // Цвет строки состояния
        [ObservableProperty] private bool _isError;

        [ObservableProperty] private Brush _statusBrush = goodBrush;

        private static readonly Brush errorBrush = new SolidColorBrush(Color.FromRgb(0x7B, 0x3B, 0x30));
        private static readonly Brush goodBrush = new SolidColorBrush(Color.FromRgb(0x30, 0x7B, 0x4F));

        // Видимость строки состояния
        [ObservableProperty] private Visibility _statusVisibility = Visibility.Hidden;
        [ObservableProperty] private double _statusOpacity = 0;
        [ObservableProperty] private bool _statusActive;

        // Содержимое TextBox
        [ObservableProperty] private string _tagText = string.Empty;

        // Сохранение тега
        [RelayCommand]
        public async Task SaveNewTag()
        {
            if (_tagList.Any(t => t.Name.Equals(TagText, StringComparison.CurrentCultureIgnoreCase)))
            {
                IsError = true;
                StatusText = "Already exist";
            }
            else
            {
                try
                {
                    Tag tag = new() { Name = TagText };

                    IsError = false;
                    StatusText = "Saved";

                    SaveTag(tag, _tagList);
                }
                catch (ArgumentException ex)
                {
                    IsError = true;
                    StatusText = ex.Message;
                }
            }

            await ShowAnimation();
        }

        private async Task ShowAnimation()
        {
            StatusActive = true;
            StatusVisibility = Visibility.Visible;

            await Task.Delay(TimeSpan.FromSeconds(1.4));

            StatusActive = false;
            StatusVisibility = Visibility.Hidden;
        }

        partial void OnIsErrorChanged(bool value)
        {
            if (!value)
            {
                StatusBrush = goodBrush;
            }
            else
            {
                StatusBrush = errorBrush;
            }
        }

        private void SaveTag(Tag tag, ObservableCollection<Tag> tagsList)
        {
            tagsList.Add(tag);

            using FileStream fileStream = new("tags.json", FileMode.Append);
            using StreamWriter writer = new(fileStream, new UTF8Encoding(true));
            writer.WriteLine(JsonSerializer.Serialize(tag));
        }
    }
}
