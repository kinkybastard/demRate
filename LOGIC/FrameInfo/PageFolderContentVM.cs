using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using demRate.MODELS;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace demRate.LOGIC.FrameInfo
{
    public partial class PageFolderContentVM : ObservableObject
    {
        private List<CapsuleImage> _capsuleImages = [];
        public ObservableCollection<CapsuleDirectory> CapsuleDirectories { get; } = [];
        public ObservableCollection<CapsuleFile> CapsuleFiles { get; } = [];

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

        public PageFolderContentVM()
        {
            // Загрузка изображений
            LoadCapsuleImages();

            // Отправка Message в PageAboutFolderVM
            _messenger = App.Messenger;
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

                CapsuleFile capsuleFile = new()
                {
                    Name = fileInfo.Name,
                    Path = filePath,
                };

                CapsuleFiles.Add(capsuleFile);
            }
        }
    }
}
