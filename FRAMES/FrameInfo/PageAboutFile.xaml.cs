using demRate.LOGIC.FrameInfo;
using System.Windows.Controls;

namespace demRate.FRAMES.FrameInfo
{
    public partial class PageAboutFile : UserControl
    {
        public PageAboutFile(PageAboutFileVM pageAboutFileVM)
        {
            InitializeComponent();

            DataContext = pageAboutFileVM;
        }
    }
}
