using demRate.LOGIC.FrameInfo;
using System.Windows.Controls;

namespace demRate.FRAMES.FrameMedia
{
    public partial class PageFolderContent : Page
    {
        private readonly PageFolderContentVM pageFolderContentVM = new();

        public PageFolderContent()
        {
            InitializeComponent();

            DataContext = pageFolderContentVM;
        }

        private void Page_SizeChanged(object sender, System.Windows.SizeChangedEventArgs e)
        {
            // Доступная для изображений ширина
            double content = e.NewSize.Width - 50; // 25 + 25 отступы от краев

            // Ширина 1 колонны
            double oneColumn = 190 + 25;

            // Если влезает в 5 колонок
            if (content >= 5 * oneColumn)
            {
                UGD_Images.Columns = 5;
            }
            else
            {
                UGD_Images.Columns = 4;
            }
        }
    }
}
