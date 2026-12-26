using demRate.LOGIC.FrameInfo;
using System.Windows.Controls;
using System.Windows.Input;

namespace demRate.FRAMES.FrameInfo
{
    public partial class PageAboutFolder : UserControl
    {
        private readonly PageAboutFolderVM pageAboutFolderVM = new();

        public PageAboutFolder()
        {
            InitializeComponent();

            DataContext = pageAboutFolderVM;
        }

        private void MouseEnter_Button(object sender, MouseEventArgs e)
        {
            Button button = (Button)sender;

            button.Opacity = 0.7;
        }

        private void MouseLeave_Button(object sender, MouseEventArgs e)
        {
            Button button = (Button)sender;

            button.Opacity = 1;
        }
    }
}
