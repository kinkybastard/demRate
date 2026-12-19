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
