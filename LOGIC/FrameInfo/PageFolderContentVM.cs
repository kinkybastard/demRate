using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using demRate.MODELS;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;

namespace demRate.LOGIC.FrameInfo
{
    public partial class PageFolderContentVM : ObservableObject
    {
        private List<CapsuleImage> _capsuleImages = [];
        public ObservableCollection<CapsuleDirectory> CapsuleDirectories { get; } = [];

        // Количество колонок в UniformGrid
        [ObservableProperty] private int _columns = 4;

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
                OnFolderNameChanged(value);
                
                if (isNewFolder == false)
                {
                    string[] clone = value.Split('\\');
                    seniorFolderName = clone;
                    isNewFolder = true;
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
            // Делим на элементы
            string[] folderName = FolderName.Split(" \\ ");
            
            if (folderName.Length != 1)
            {
                // Убираем последний элемент
                string[] withoutLast = folderName.Take(folderName.Length - 1).ToArray();
                string newFolder = String.Join('\\', withoutLast);

                FolderName = newFolder;
            }
        }

        [RelayCommand]
        private void NavigateForward()
        {
            // Делим на элементы
            string[] folderName = FolderName.Split(" \\ ");

            if (folderName.Length < _seniorFolderName.Length)
            {
                // Создаем новый путь + добавляем следующий элемент из _seniorFolderName
                string[] withLast = new string[folderName.Length + 1];
                Array.Copy(folderName, withLast, folderName.Length);
                withLast[folderName.Length] = _seniorFolderName[folderName.Length];

                string newFolder = String.Join('\\', withLast);

                FolderName= newFolder;
            }
        }

        [RelayCommand]
        private void OpenDirectory(string path)
        {
            _isNewFolder = false;
            FolderName = path;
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
            }
        }
    }
}
