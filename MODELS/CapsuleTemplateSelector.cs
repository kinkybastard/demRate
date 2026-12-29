using demRate.MODELS;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace demRate.MODELS
{
    public sealed class CapsuleTemplateSelector : DataTemplateSelector
    {
        public static readonly HashSet<string> VideoExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".mp4", ".avi", ".mkv", ".mov", ".wmv", ".m4v", ".webm"
    };

        public DataTemplate? VideoTemplate { get; set; }
        public DataTemplate? ImageTemplate { get; set; }

        public override DataTemplate? SelectTemplate(object item, DependencyObject container)
        {
            if (item is not CapsuleFile cf) return null;

            bool isVideo = VideoExtensions.Contains(Path.GetExtension(cf.Path));
            return isVideo ? VideoTemplate : ImageTemplate;
        }
    }
}
