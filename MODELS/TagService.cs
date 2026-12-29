using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using System.IO;

namespace demRate.MODELS
{
    public class TagService
    {
        public ObservableCollection<Tag> Tags { get; } = [];

        public void Load()
        {
            Tags.Clear();

            if (!File.Exists("tags.json"))
                return;

            foreach (string line in File.ReadLines("tags.json"))
            {
                string trimmed = line.Trim();
                if (trimmed.Length == 0)
                    continue;

                Tag? tag = JsonSerializer.Deserialize<Tag>(trimmed);
                if (tag is not null)
                    Tags.Add(tag);
            }
        }

        public void Add(Tag tag)
        {
            if (Tags.Any(t => t.Name == tag.Name))
                return;

            Tags.Add(tag);
        }
    }
}
