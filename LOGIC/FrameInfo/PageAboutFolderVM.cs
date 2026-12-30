using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using demRate.MODELS;
using demRate.WINDOWS;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace demRate.LOGIC.FrameInfo
{
    public partial class PageAboutFolderVM : ObservableObject
    {
        public ObservableCollection<Tag> TagList { get; } = [];

        [ObservableProperty] private string _folderName;

        // Доступные расширения файлов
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

        // Количество видео
        private string _videosCount = "no videos";
        public string VideosCount
        {
            get => _videosCount;
            set
            {
                if (int.TryParse(value, out var parsed))
                {
                    int _videosCountParsed = parsed;

                    if (_videosCountParsed == 0)
                    {
                        _videosCount = $"no videos";
                    }
                    else if (_videosCountParsed == 1)
                    {
                        _videosCount = $"{value} video";
                    }
                    else
                    {
                        _videosCount = $"{value} videos";
                    }

                    OnPropertyChanged(nameof(VideosCount));
                }
            }
        }

        // Количество изображений
        private string _imagesCount = "no images";
        public string ImagesCount
        {
            get => _imagesCount;
            set
            {
                if (int.TryParse(value, out var parsed))
                {
                    int _imagesCountParsed = parsed;

                    if (_imagesCountParsed == 0)
                    {
                        _imagesCount = $"no images";
                    }
                    else if (_imagesCountParsed == 1)
                    {
                        _imagesCount = $"{value} image";
                    }
                    else
                    {
                        _imagesCount = $"{value} images";
                    }

                    OnPropertyChanged(nameof(ImagesCount));
                }
            }
        }

        // Размер видео
        private string _videosWeight = "unknown weight";
        public string VideosWeight
        {
            get => _videosWeight;
            set
            {
                if (int.TryParse(value, out var parsed))
                {
                    int _videosWeightParsed = parsed;

                    if (_videosWeightParsed > 1000)
                    {
                        _videosWeight = $"{value} GB";
                    }
                    else
                    {
                        _videosWeight = $"{value} MB";
                    }

                    OnPropertyChanged(nameof(VideosWeight));
                }
            }
        }

        // Размер изображений
        private string _imagesWeight = "unknown weight";
        public string ImagesWeight
        {
            get => _imagesWeight;
            set
            {
                if (int.TryParse(value, out var parsed))
                {
                    int _imagesWeightParsed = parsed;

                    if (_imagesWeightParsed > 1000)
                    {
                        _imagesWeight = $"{value} GB";
                    }
                    else
                    {
                        _imagesWeight = $"{value} MB";
                    }

                    OnPropertyChanged(nameof(ImagesWeight));
                }
            }
        }

        private readonly IMessenger _messenger;

        [ObservableProperty]
        private bool _star1IsChecked = false;
        [ObservableProperty]
        private bool _star2IsChecked = false;
        [ObservableProperty]
        private bool _star3IsChecked = false;
        [ObservableProperty]
        private bool _star0IsChecked = false;


        int?[] _filterStars = [null, null, null, null];

        [RelayCommand]
        private void ToggleStar(string starName)
        {
            switch (starName)
            {
                case "1":
                    if (Star1IsChecked == true)
                    {
                        Star0IsChecked = false;

                        _filterStars[0] = 1;
                    }
                    else
                    {
                        _filterStars[0] = null;
                    }
                    break;

                case "2":
                    if (Star2IsChecked == true)
                    {
                        Star0IsChecked = false;

                        _filterStars[1] = 2;
                    }
                    else
                    {
                        _filterStars[1] = null;
                    }
                    break;

                case "3":
                    if (Star3IsChecked == true)
                    {
                        Star0IsChecked = false;

                        _filterStars[2] = 3;
                    }
                    else
                    {
                        _filterStars[2] = null;
                    }
                    break;

                case "0":
                    if (Star0IsChecked == true)
                    {
                        Star1IsChecked = false;
                        Star2IsChecked = false;
                        Star3IsChecked = false;
                        
                        _filterStars = [null, null, null, 0];
                    }
                    else
                    {
                        _filterStars[3] = null;
                    }
                    break;
            }

            _messenger.Send(new FilterStarsMessage(_filterStars?.ToArray()));
        }

        HashSet<string> _filterTags = [];

        [RelayCommand]
        private void ToggleTag(string tagName)
        {
            if (_filterTags.Contains(tagName))
            {
                _filterTags.Remove(tagName);
            }
            else
            {
                _filterTags.Add(tagName);
            }

            _messenger.Send(new FilterTagsMessage(_filterTags.ToHashSet()));
        }

        public PageAboutFolderVM(TagService tagService)
        {
            _messenger = App.Messenger;

            // Принимаем сообщение (FolderName) из PageFolderContentVM
            App.Messenger.Register<PageAboutFolderVM, FolderNameMessage, string>(
                this,
                "PageFolderContent",
                (r, m) => r.FolderName = m.Value);

            // Загрузка тегов
            TagList = tagService.Tags;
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

        partial void OnFolderNameChanged(string value)
        {
            // Список файлов в папке
            string[] filesList = Directory.GetFiles(value);

            int imagesCount = 0;
            int totalImagesWeight = 0;

            int videosCount = 0;
            int totalVideosWeight = 0;

            foreach (string file in filesList)
            {
                FileInfo fileInfo = new FileInfo(file);
                
                // Изображения
                if (ImagesExtensions.Contains(fileInfo.Extension))
                {
                    imagesCount++;
                    totalImagesWeight += (int)fileInfo.Length;
                }

                // Видео
                if (VideosExtensions.Contains(fileInfo.Extension))
                {
                    videosCount++;
                    totalVideosWeight += (int)fileInfo.Length;
                }
            }

            ImagesCount = imagesCount.ToString();
            VideosCount = videosCount.ToString();

            // Перевод байт в мегабайты
            ImagesWeight = (totalImagesWeight / (1024 * 1024)).ToString();
            VideosWeight = (totalVideosWeight / (1024 * 1024)).ToString();
        }
    }
}
