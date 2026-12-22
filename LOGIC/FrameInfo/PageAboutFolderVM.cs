using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using demRate.MODELS;
using demRate.WINDOWS;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;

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

        public PageAboutFolderVM()
        {
            // Принимаем сообщение (FolderName) из PageFolderContentVM
            App.Messenger.Register<PageAboutFolderVM, FolderNameMessage, string>(
                this,
                "PageFolderContent",
                (r, m) => r.FolderName = m.Value);

            // Загрузка тегов
            List<Tag> tags = LoadTags();
            
            foreach (Tag tag in tags)
            {
                TagList.Add(tag);
            }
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

        private List<Tag> LoadTags()
        {
            if (!File.Exists("tags.json"))
            {
                return [];
            }

            var tags = new List<Tag>();

            foreach (string line in File.ReadLines("tags.json"))
            {
                string trimmed = line.Trim();
                if (trimmed.Length == 0)
                {
                    continue;
                }

                Tag? tag = JsonSerializer.Deserialize<Tag>(trimmed);
                if (tag != null)
                {
                    tags.Add(tag);
                }
            }

            return tags;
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
