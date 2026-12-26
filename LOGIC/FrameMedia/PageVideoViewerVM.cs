using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using demRate.MODELS;

namespace demRate.LOGIC.FrameMedia
{
    public partial class PageVideoViewerVM : ObservableObject
    {
        private readonly IMessenger _messenger;

        public PageVideoViewerVM()
        {
            _messenger = App.Messenger;
        }

        [RelayCommand]
        private void ReturnBack()
        {
            _messenger.Send(new ReturnToPageFolderContent());
        }
    }
}
