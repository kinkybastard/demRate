using CommunityToolkit.Mvvm.Input;
using demRate.MODELS;
using demRate.WINDOWS;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace demRate.LOGIC.FrameInfo
{
    public partial class PageAboutFolderVM
    {
        public ObservableCollection<Tag> TagList { get; } = new ObservableCollection<Tag>();

        public PageAboutFolderVM()
        {
            // Загрузка тегов
            List<Tag> tags = LoadTags();
            
            foreach (Tag tag in tags)
            {
                TagList.Add(tag);
            }

            Debug.WriteLine(TagList.Count);
        }

        [RelayCommand]
        private void AddTag()
        {
            WindowAddTag windowAddTag = new WindowAddTag(TagList);

            if (!windowAddTag.IsActive)
            {
                windowAddTag.ShowDialog();
            }
        }

        private List<Tag> LoadTags()
        {
            if (!File.Exists("tags.json"))
            {
                return [];
            }

            var tags = new List<Tag>();

            foreach (string line in File.ReadLines("tags.json"))
            {
                string trimmed = line.Trim();
                if (trimmed.Length == 0)
                {
                    continue;
                }

                Tag? tag = JsonSerializer.Deserialize<Tag>(trimmed);
                if (tag != null)
                {
                    tags.Add(tag);
                }
            }

            return tags;
        }
    }
}
