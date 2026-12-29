using System.Drawing;
using System.Windows.Media.Imaging;

namespace demRate.MODELS
{
    public class CapsuleFile
    {
        public string Name { get; init; } = string.Empty;
        public string Path { get; init; } = string.Empty;
        public BitmapImage? VideoPreview { get; set; }
    }
}
