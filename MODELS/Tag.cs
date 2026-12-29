using CommunityToolkit.Mvvm.ComponentModel;

namespace demRate.MODELS
{
    public partial class Tag : ObservableObject
    {
        [ObservableProperty] private bool _isSelected;
        private string _name = string.Empty;

        public string Name 
        { 
            get => _name;
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("Write something");

                if (value.Any(char.IsWhiteSpace))
                    throw new ArgumentException("Without spaces");

                if (value.Length > 12)
                    throw new ArgumentException("Maximum 12 characters");

                _name = value;
            }
        }
    }
}
