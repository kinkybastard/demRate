using System;
using System.Collections.Generic;
using System.Text;

namespace demRate.MODELS
{
    public class Tag
    {
        private string _name = string.Empty;

        public string Name 
        { 
            get => _name; 
            set 
            { 
                if (value == null)
                {
                    throw new ArgumentException("The tag name must not be empty");
                }

                if (value.Length >= 12)
                {
                    throw new ArgumentException("A tag name should not exceed 12 characters");
                }

                 _name = value;
            } 
        }

        public Tag(string name)
        {
            Name = name;
        }
    }
}
