using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using demRate.MODELS;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Windows;
using System.Windows.Media.Imaging;

namespace demRate.LOGIC.FrameInfo
{
    public partial class PageFolderContentVM : ObservableObject
    {
        private List<CapsuleImage> _capsuleImages = [];

        public ObservableCollection<CapsuleDirectory> CapsuleDirectories { get; } = [];

        [ObservableProperty]
        public ObservableCollection<CapsuleFile> _capsuleFiles = [];
        public List<CapsuleFile> CapsuleFilesOriginal { get; set; } = [];
        public List<CapsuleFile> CapsuleFilesFiltered { get; set; } = [];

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

        // Количество колонок в UniformGrid
        [ObservableProperty] private int _columns = 4;
        [ObservableProperty] private int _filesColumns = 5;

        private readonly IMessenger _messenger;

        bool _isNewFolder = false;
        string[] _seniorFolderName = [];

        // Название папки
        private string _folderName = string.Empty;
        public string FolderName
        {
            get => _folderName.Replace("\\", " \\ ");
            set
            {
                _messenger.Send(new FolderNameMessage(value), "PageFolderContent");
                CapsuleDirectories.Clear();
                CapsuleFiles.Clear();
                OnFolderNameChanged(value);
                
                if (_isNewFolder == false)
                {
                    string[] clone = value.Split('\\');
                    _seniorFolderName = clone;
                    _isNewFolder = true;
                }

                _folderName = value;
                OnPropertyChanged(nameof(FolderName));
            }
        }

        [ObservableProperty]
        private int?[] _filterStars;

        [ObservableProperty]
        private HashSet<string> _filterTags;

        private void ApplyFilters()
        {
            // Загружаем медиа с оценкой/тегами
            ReadRatedVideos();

            // Здесь найденные медиа с оценкой/тегами
            List<RatedMediaFile> mediaFiles = [];
            List<CapsuleFile> unratedMediaFiles = [];

            bool starsAllNull = FilterStars != null
                                && FilterStars[0] is null
                                && FilterStars[1] is null
                                && FilterStars[2] is null
                                && FilterStars[3] is null;

            // Не используем фильтрацию, если нет фильтров
            if ((FilterStars == null || starsAllNull) && (FilterTags?.Count == 0 || FilterTags == null)) { CapsuleFiles = new ObservableCollection<CapsuleFile>(CapsuleFilesOriginal); return; }

            // Получаем список файлов в выбранной папке
            foreach (string filePath in Directory.GetFiles(_folderName))
            {
                FileInfo fileInfo = new(filePath);

                // Пропускаем файл, если он не поддерживается
                if (!ImagesExtensions.Contains(fileInfo.Extension.ToLowerInvariant()) && !VideosExtensions.Contains(fileInfo.Extension.ToLowerInvariant()) && !AudioExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
                {
                    continue;
                }

                // Создаем HASH код для каждого файла
                using var stream = File.OpenRead(filePath);
                using var hash = SHA256.Create();
                byte[] bytes = hash.ComputeHash(stream);
                string stringBytes = Convert.ToHexStringLower(bytes);

                // Сравниваем файлы в папке и загруженное медиа
                RatedMediaFile? mediaFile = RatedMedia.FirstOrDefault(m => m.Id == stringBytes);

                // Отделяем оцененные/тегнутые файлы от нетронутых
                if (mediaFile != null)
                {
                    mediaFiles.Add(mediaFile);
                }
                else
                {
                    SaveCapsuleFiles(fileInfo, unratedMediaFiles);
                }
            }

            // Сразу выводим список неоцененных файлов, если Stars = Unrated (0) и нет других оценок
            bool starsOnlyUnrated = FilterStars != null
                                    && FilterStars[0] is null
                                    && FilterStars[1] is null
                                    && FilterStars[2] is null
                                    && FilterStars[3] == 0;

            if (starsOnlyUnrated) { CapsuleFiles = new ObservableCollection<CapsuleFile>(unratedMediaFiles); return; }

            // Здесь найденные медиа с оценкой/тегами
            List<RatedMediaFile> ratedMediaFiles = [];

            // Находим файлы с оценкой/тегом
            foreach (RatedMediaFile ratedMediaFile in mediaFiles)
            {
                bool filterStarInMediaFiles = false;
                bool filterTagInMediaFiles = false;

                // Если оценка файла совпадает с фильтром
                if (FilterStars != null)
                {
                    if (ratedMediaFile.Rate == FilterStars[0] || ratedMediaFile.Rate == FilterStars[1] || ratedMediaFile.Rate == FilterStars[2] || ratedMediaFile.Rate == FilterStars[3])
                    {
                        filterStarInMediaFiles = true;
                    }
                }

                // Если тег совпадает с фильтром
                foreach (Tag tag in ratedMediaFile.TagList)
                {
                    if (FilterTags == null) { break; }

                    filterTagInMediaFiles = FilterTags.Contains(tag.Name);

                    if (filterTagInMediaFiles) { break; }
                }

                // То сохраняем медиафайл
                if (filterStarInMediaFiles || filterTagInMediaFiles)
                {
                    ratedMediaFiles.Add(ratedMediaFile);
                }
            }

            // Сохраняем файлы с оценкой/тегом в коллекцию
            CapsuleFiles.Clear();

            foreach (RatedMediaFile file in ratedMediaFiles)
            {
                FileInfo fileInfo = new(file.FullPath);

                if (ImagesExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
                {
                    CapsuleFile capsuleImage = new()
                    {
                        Name = fileInfo.Name,
                        Path = file.FullPath,
                    };

                    CapsuleFiles.Add(capsuleImage);
                }

                if (VideosExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
                {
                    BitmapImage bitmapImage = CreateVideoPreview(fileInfo.FullName);

                    CapsuleFile capsuleVideo = new()
                    {
                        Name = fileInfo.Name,
                        Path = file.FullPath,
                        VideoPreview = bitmapImage
                    };

                    CapsuleFiles.Add(capsuleVideo);
                }

                if (AudioExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
                {
                    CapsuleFile capsuleAudio = new()
                    {
                        Name = fileInfo.Name,
                        Path = file.FullPath,
                    };

                    CapsuleFiles.Add(capsuleAudio);
                }
            }
        }

        partial void OnFilterTagsChanged(HashSet<string> value)
        {
            ApplyFilters();
        }

        partial void OnFilterStarsChanged(int?[] value)
        {
            ApplyFilters();
        }

        public PageFolderContentVM()
        {
            // Загрузка изображений
            LoadCapsuleImages();

            // Отправка Message в PageAboutFolderVM
            _messenger = App.Messenger;

            // Получение фильтров из PageAboutFolderVM
            App.Messenger.Register<PageFolderContentVM, FilterStarsMessage>(this, (r, m) => r.FilterStars = m.Value);
            App.Messenger.Register<PageFolderContentVM, FilterTagsMessage>(this, (r, m) => r.FilterTags = m.Value);
        }

        [RelayCommand]
        private void OpenFolder()
        {
            // Создаем окно выбора
            OpenFolderDialog folderDialog = new()
            {
                Title = "Select folder",
                Multiselect = false,
            };

            // Показываем окно выбора
            bool? result = folderDialog.ShowDialog();

            if (result == true)
            {
                // Очищаем историю и сохраняем выбранную папку
                _isNewFolder = false;
                FolderName = folderDialog.FolderName;
            }
        }




        private List<CapsuleFile> SaveCapsuleFiles(FileInfo fileInfo, List<CapsuleFile> capsuleFiles)
        {
            if (ImagesExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
            {
                CapsuleFile capsuleImage = new()
                {
                    Name = fileInfo.Name,
                    Path = fileInfo.FullName,
                };

                capsuleFiles.Add(capsuleImage);
            }

            if (VideosExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
            {
                BitmapImage bitmapImage = CreateVideoPreview(fileInfo.FullName);

                CapsuleFile capsuleVideo = new()
                {
                    Name = fileInfo.Name,
                    Path = fileInfo.FullName,
                    VideoPreview = bitmapImage
                };

                capsuleFiles.Add(capsuleVideo);
            }

            if (AudioExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
            {
                CapsuleFile capsuleAudio = new()
                {
                    Name = fileInfo.Name,
                    Path = fileInfo.FullName,
                };

                capsuleFiles.Add(capsuleAudio);
            }

            return capsuleFiles;
        }





        [RelayCommand]
        private void NavigateBack()
        {
            string? parent = Path.GetDirectoryName(_folderName);
            if (parent != null)
                FolderName = parent;
        }

        [RelayCommand]
        private void NavigateForward()
        {
            string[] current = _folderName.Split('\\', StringSplitOptions.RemoveEmptyEntries);
            string[] senior = _seniorFolderName;

            if (current.Length < senior.Length)
            {
                string next = senior[current.Length];
                FolderName = Path.Combine(_folderName, next);
            }
        }

        [RelayCommand]
        private void OpenDirectory(string path)
        {
            _isNewFolder = false;
            FolderName = path;
        }

        [RelayCommand]
        private void OpenFile(string path)
        {
            FileInfo fileInfo = new(path);
            List<string> pathsList = [];

            // Отправляем в окно воспроизведения
            // Список фотографий
            if (ImagesExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
            {
                foreach (CapsuleFile file in CapsuleFiles)
                {
                    if (ImagesExtensions.Contains(Path.GetExtension(file.Path).ToLowerInvariant()))
                    {
                        pathsList.Add(file.Path);
                    }
                }
            }
            // Список видео
            if (VideosExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
            {
                foreach (CapsuleFile file in CapsuleFiles)
                {;
                    if (VideosExtensions.Contains(Path.GetExtension(file.Path).ToLowerInvariant()))
                    {
                        pathsList.Add(file.Path);
                    }
                }
            }
            // Список аудио
            if (AudioExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
            {
                foreach (CapsuleFile file in CapsuleFiles)
                {
                    if (AudioExtensions.Contains(Path.GetExtension(file.Path).ToLowerInvariant()))
                    {
                        pathsList.Add(file.Path);
                    }
                }
            }

            _messenger.Send(new PathsListMessage(pathsList), "PageFolderContent");
            _messenger.Send(new FileNameMessage(path), "PageFolderContent");
        }

        private void LoadCapsuleImages()
        {
            string imagesPath = "C:\\Users\\invincible\\source\\repos\\demRate\\MEDIA\\IMAGES\\";

            // Проходимся по каждому изображению в папке
            foreach (string path in Directory.GetFiles(imagesPath))
            {
                FileInfo fileInfo = new(path);

                // Убираем название расширения
                string fileName = Path.GetFileNameWithoutExtension(fileInfo.Name);
                string pathName = fileInfo.FullName;

                CapsuleImage capsuleImage = new()
                {
                    Name = fileName,
                    ImagePath = pathName,
                };

                _capsuleImages.Add(capsuleImage);
            }
        }

        List<RatedMediaFile> RatedMedia;
        private void ReadRatedVideos()
        {
            string filePath = "ratedVideos.json";

            if (!File.Exists(filePath) || new FileInfo(filePath).Length == 0)
            {
                File.WriteAllText(filePath, "");
                RatedMedia = [];
                return;
            }

            List<RatedMediaFile> result = new();

            foreach (string line in File.ReadLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                RatedMediaFile? item = JsonSerializer.Deserialize<RatedMediaFile>(line);
                if (item is not null)
                    result.Add(item);
            }

            RatedMedia = result;
        }

        private void OnFolderNameChanged(string currentFolderName)
        {
            // Проходимся по каждому подкаталогу
            foreach (string subDirectoryPath in Directory.GetDirectories(currentFolderName))
            {
                DirectoryInfo directory = new(subDirectoryPath);

                CapsuleImage? capsuleImage = _capsuleImages.FirstOrDefault(c => c.Name == directory.Name);

                if (capsuleImage != null)
                {
                    CapsuleDirectory capsuleDirectory = new()
                    {
                        Path = subDirectoryPath,
                        CapsuleImage = capsuleImage
                    };

                    CapsuleDirectories.Add(capsuleDirectory);
                }
                else
                {
                    CapsuleDirectory capsuleDirectory = new()
                    {
                        Path = subDirectoryPath,
                        CapsuleImage = { Name = "defaultImage", ImagePath = "C:\\Users\\invincible\\Desktop\\_defaultImage.jpg" }
                    };

                    CapsuleDirectories.Add(capsuleDirectory);
                }
            }

            // Проходимся по каждому файлу
            foreach (string filePath in Directory.GetFiles(currentFolderName))
            {
                FileInfo fileInfo = new(filePath);

                if (!ImagesExtensions.Contains(fileInfo.Extension.ToLowerInvariant()) && !VideosExtensions.Contains(fileInfo.Extension.ToLowerInvariant()) && !AudioExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
                {
                    continue;
                }

                if (ImagesExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
                {
                    CapsuleFile capsuleImage = new()
                    {
                        Name = fileInfo.Name,
                        Path = filePath,
                    };

                    CapsuleFiles.Add(capsuleImage);
                }

                if (VideosExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
                {
                    BitmapImage bitmapImage = CreateVideoPreview(fileInfo.FullName);

                    CapsuleFile capsuleVideo = new()
                    {
                        Name = fileInfo.Name,
                        Path = filePath,
                        VideoPreview = bitmapImage
                    };

                    CapsuleFiles.Add(capsuleVideo);
                }

                if (AudioExtensions.Contains(fileInfo.Extension.ToLowerInvariant()))
                {
                    CapsuleFile capsuleAudio= new()
                    {
                        Name = fileInfo.Name,
                        Path = filePath
                    };

                    CapsuleFiles.Add(capsuleAudio);
                }
            }

            CapsuleFilesOriginal = [.. CapsuleFiles];
        }

        private static BitmapImage CreateVideoPreview(string filePath)
        {
            //string appDir = AppDomain.CurrentDomain.BaseDirectory;
            //string ffmpeg = Path.Combine(appDir, "ffmpeg.exe");
            string ffmpeg = "ffmpeg.exe";

            ProcessStartInfo psi = new(ffmpeg)
            {
                Arguments = $"-y -ss 00:00:05 -i \"{filePath}\" -vf scale=320:-1 -f image2pipe -vcodec mjpeg -q:v 7 -frames:v 1 -",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };

            using Process p = Process.Start(psi);
            using MemoryStream ms = new();
            p.StandardOutput.BaseStream.CopyTo(ms);
            p.WaitForExit();

            ms.Position = 0;

            BitmapImage bmp = new();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.StreamSource = ms;
            bmp.DecodePixelWidth = 320;
            bmp.EndInit();
            bmp.Freeze();

            return bmp;
        }

    }
}
