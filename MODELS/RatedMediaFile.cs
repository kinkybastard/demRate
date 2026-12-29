using System;
using System.Collections.Generic;
using System.Text;

namespace demRate.MODELS
{
    public class RatedMediaFile
    {
        public string Id { get; init; }
        public string FullPath { get; set; }
        public int Rate { get; set; }
        public List<Tag> TagList { get; set; }
    }
}
