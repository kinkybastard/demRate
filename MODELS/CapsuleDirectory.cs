namespace demRate.MODELS
{
    public class CapsuleDirectory
    {
        public string Path { get; init; } = "";
        public CapsuleImage CapsuleImage { get; init; } = new();
        public bool IsDefaultImage => CapsuleImage?.Name == "defaultImage";
        public string FolderDisplayName => System.IO.Path.GetFileName(Path.TrimEnd('\\'));
    }
}
