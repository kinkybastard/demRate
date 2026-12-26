using demRate.LOGIC.FrameInfo;
using System.Windows.Controls;

namespace demRate.FRAMES.FrameMedia
{
    public partial class PageFolderContent : UserControl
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
            // FilesColumns увеличивается вместе с Columns
            if (content >= 5 * oneColumn)
            {
                // Можно добавить максимальное количество колонок для пользователя
                pageFolderContentVM.Columns = 5;
                pageFolderContentVM.FilesColumns = 6;
            }
            else
            {
                pageFolderContentVM.Columns = 4;
                pageFolderContentVM.FilesColumns = 5;
            }
        }
    }
}
