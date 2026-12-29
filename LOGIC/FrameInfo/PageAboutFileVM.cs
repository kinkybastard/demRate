using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using demRate.MODELS;
using demRate.WINDOWS;
using System.Collections.ObjectModel;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Shapes;

namespace demRate.LOGIC.FrameInfo
{
    public partial class PageAboutFileVM : ObservableObject
    {
        public ObservableCollection<Tag> TagList { get; } = [];
        private List<Tag> TagListToSave => CurrentFile?.TagList ?? [];

        private readonly IMessenger _messenger;

        [ObservableProperty]
        private bool star0IsChecked = true;
        [ObservableProperty]
        private bool star1IsChecked;
        [ObservableProperty]
        private bool star2IsChecked;
        [ObservableProperty]
        private bool star3IsChecked;
        [ObservableProperty]
        private int _currentFileRate;
        [ObservableProperty]
        private string _fileName;
        [ObservableProperty]
        private RatedMediaFile? _currentFile;

        public PageAboutFileVM(TagService tagService)
        {
            // Принимаем сообщение (FileName) из PageVideoViewer.xaml.cs
            App.Messenger.Register<PageAboutFileVM, FileNameMessage, string>(
                this,
                "PageAboutFile",
                (r, m) => r.FileName = m.Value);

            _messenger = App.Messenger;

            // Загрузка тегов
            TagList = tagService.Tags;

            //foreach (Tag tag in tags)
            //{
            //    TagList.Add(tag);
            //}
        }

        [RelayCommand]
        private void ToggleStar(string starName)
        {
            Star0IsChecked = false;
            Star1IsChecked = false;
            Star2IsChecked = false;
            Star3IsChecked = false;

            switch (starName)
            {
                case "0": Star0IsChecked = true; CurrentFile.Rate = 0; break;
                case "1": Star1IsChecked = true; CurrentFile.Rate = 1; break;
                case "2": Star2IsChecked = true; CurrentFile.Rate = 2; break;
                case "3": Star3IsChecked = true; CurrentFile.Rate = 3; break;
            }

            SaveRatedVideo();
        }

        [RelayCommand]
        private void AddTag()
        {
            WindowAddTag windowAddTag = new WindowAddTag(TagList);

            if (!windowAddTag.IsActive)
            {
                windowAddTag.ShowDialog();
            }
        }

        private void SaveRatedVideo()
        {
            var lines = _ratedVideoId.Values
                .Select(f => JsonSerializer.Serialize(f))
                .ToList();

            File.WriteAllLines("ratedVideos.json", lines);
        }

        [RelayCommand]
        private void ToggleTag(string tagName)
        {
            // Поиск такого же тега для сохранения
            int indexToSave = TagListToSave.FindIndex(t => t.Name == tagName);

            if (indexToSave >= 0)
            {
                TagListToSave.RemoveAt(indexToSave);
            }
            else
            {
                Tag? source = TagList.FirstOrDefault(t => t.Name == tagName);
                TagListToSave.Add(source!);
            }

            CurrentFile.TagList = TagListToSave;

            SaveRatedVideo();
        }

        Dictionary<string, RatedMediaFile> _ratedVideoId = new();
        // Пользователь открыл файл
        partial void OnFileNameChanged(string value)
        {
            // Создаем HASH код для файла
            using var stream = File.OpenRead(value);
            using var hash = SHA256.Create();
            byte[] bytes = hash.ComputeHash(stream);
            string stringBytes = Convert.ToHexStringLower(bytes);

            if (!File.Exists("ratedVideos.json"))
            {
                File.Create("ratedVideos.json").Dispose();
            }

            // Сбрасываем предыдущий файл
            CurrentFile = null;

            // Находим существующий объект по HASH коду
            foreach (string line in File.ReadLines("ratedVideos.json"))
            {
                string trimmed = line.Trim();
                if (trimmed.Length == 0)
                {
                    continue;
                }

                RatedMediaFile? mediaFile = JsonSerializer.Deserialize<RatedMediaFile>(trimmed);
                if (mediaFile != null && mediaFile.Id == stringBytes)
                {
                    CurrentFile = mediaFile;
                    _ratedVideoId[mediaFile.Id] = mediaFile;
                    break;
                }
            }

            // Если такого файла не нашлось, создаем новый
            if (CurrentFile == null)
            {
                RatedMediaFile ratedMediaFile = new()
                {
                    Id = stringBytes,
                    FullPath = value,
                    Rate = 0,
                    TagList = [],
                };

                CurrentFile = ratedMediaFile;
                _ratedVideoId[CurrentFile.Id] = CurrentFile;
            }

            // Обновляем UI
            Star0IsChecked = CurrentFile.Rate == 0;
            Star1IsChecked = CurrentFile.Rate == 1;
            Star2IsChecked = CurrentFile.Rate == 2;
            Star3IsChecked = CurrentFile.Rate == 3;

            var selected = CurrentFile?.TagList ?? [];

            foreach (var tag in TagList)
                tag.IsSelected = selected.Any(t => t.Name == tag.Name);


        }
    }
}
