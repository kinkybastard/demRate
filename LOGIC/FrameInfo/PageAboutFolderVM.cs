using CommunityToolkit.Mvvm.Input;
using demRate.WINDOWS;

namespace demRate.LOGIC.FrameInfo
{
    public partial class PageAboutFolderVM
    {
        [RelayCommand]
        private static void AddTag()
        {
            WindowAddTag windowAddTag = new();

            if (!windowAddTag.IsActive)
            {
                windowAddTag.ShowDialog();
            }
        }
    }
}
