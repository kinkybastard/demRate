using CommunityToolkit.Mvvm.Messaging.Messages;
namespace demRate.MODELS
{
    public class FolderNameMessage : ValueChangedMessage<string>
    {
        public FolderNameMessage(string value) : base(value) { }
    }

    public class FileNameMessage : ValueChangedMessage<string>
    {
        public FileNameMessage(string value) : base(value) { }
    }

    public class ReturnToPageFolderContent;
}
