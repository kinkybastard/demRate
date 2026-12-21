using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using demRate.MODELS;
using Microsoft.Win32;
using System.Text;

namespace demRate.LOGIC.FrameInfo
{
    public partial class PageFolderContentVM : ObservableObject
    {
        private readonly List<string> _foldersHistory = new();
        private int _folderHistoryIndex = 0;

        private readonly IMessenger _messenger;
        public PageFolderContentVM()
        {
            _messenger = App.Messenger;
        }

        private string _folderName = string.Empty;
        public string FolderName
        {
            get => _folderName;
            set
            {
                _messenger.Send(new FolderNameMessage(value), "PageFolderContent");

                // Добавляем к \ пробелы слева и справа
                if (value.Contains('\\'))
                {
                    StringBuilder stringBuilder = new();
                    foreach (char letter in value)
                    {
                        if (letter == '\\')
                        {
                            stringBuilder.Append(" \\ ");
                        }
                        else
                        {
                            stringBuilder.Append(letter);
                        }
                    }

                    _folderName = stringBuilder.ToString();
                }
                else
                {
                    _folderName = value;
                }

                bool noMatches = true;
                // Если пользователь сменил папку, сохраняем путь
                foreach (string folder in _foldersHistory)
                {
                    if (folder == value) noMatches = false;
                }


                if (noMatches == true)
                {
                    _foldersHistory.Add(value);
                    _folderHistoryIndex = _foldersHistory.Count - 1;
                }

                //string test = "";
                //foreach (string folder in _foldersHistory)
                //{
                //    test += folder + _folderHistoryIndex.ToString() + '\n';
                //}

                //MessageBox.Show(test);

                OnPropertyChanged(nameof(FolderName));
            }
        }

        [RelayCommand]
        private void OpenFolder()
        {
            OpenFolderDialog folderDialog = new()
            {
                Title = "Select folder",
                Multiselect = false,
            };

            bool? result = folderDialog.ShowDialog();

            if (result == true)
            {
                string folderName = folderDialog.FolderName;
                _foldersHistory.Clear();
                FolderName = folderDialog.FolderName;
            }
        }

        [RelayCommand]
        private void NavigateBack()
        {
            string[] folderNameSeparated = FolderName.Split('\\');

            if (folderNameSeparated.Count() != 1)
            {
                string[] newFolderNameSeparated = new string[folderNameSeparated.Length - 1];

                for (int i = 0; i < folderNameSeparated.Length - 1; i++)
                {
                    newFolderNameSeparated[i] = folderNameSeparated[i].Trim();
                }

                string newFolder = String.Join('\\', newFolderNameSeparated);

                _folderHistoryIndex += 1;

                FolderName = newFolder;
            }
        }

        [RelayCommand]
        private void NavigateForward()
        {
            if (_folderHistoryIndex > 0)
            {
                _folderHistoryIndex -= 1;
                FolderName = _foldersHistory[_folderHistoryIndex];
            }
        }
    }
}
