using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using demRate.MODELS;

namespace demRate.LOGIC.FrameMedia
{
    public partial class PageImageViewerVM : ObservableObject
    {
        private readonly IMessenger _messenger;
        public int TotalImagesCount { get; set; }

        [ObservableProperty]
        private bool _isFullscreen;

        [ObservableProperty]
        public int _currentPathIndex;

        [ObservableProperty]
        private string _currentImagePath;

        [ObservableProperty]
        private List<string> _imagesPaths;

        public PageImageViewerVM()
        {
            _messenger = App.Messenger;
        }

        partial void OnImagesPathsChanged(List<string> value)
        {
            TotalImagesCount = value.Count;
            CurrentPathIndex = value.FindIndex(x => x == _currentImagePath) + 1;
        }

        [RelayCommand]
        private void NextImage()
        {
            if (CurrentPathIndex < TotalImagesCount)
            {
                CurrentPathIndex++;
                CurrentImagePath = ImagesPaths[CurrentPathIndex - 1];
            }
        }

        [RelayCommand]
        private void PreviousImage()
        {
            if (CurrentPathIndex > 1)
            {
                CurrentPathIndex--;
                CurrentImagePath = ImagesPaths[CurrentPathIndex - 1];
            }
        }

        [RelayCommand]
        private void ToggleFullscreen()
        {
            if (IsFullscreen == false)
            {
                IsFullscreen = true;
            }
            else
            {
                IsFullscreen = false;
            }
        }

        [RelayCommand]
        private void ExitFromPage()
        {
            _messenger.Send(new ReturnToPageFolderContent());
        }
    }
}
