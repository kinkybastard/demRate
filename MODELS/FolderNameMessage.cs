using CommunityToolkit.Mvvm.Messaging.Messages;
namespace demRate.MODELS
{
    public class FolderNameMessage : ValueChangedMessage<string>
    {
        public FolderNameMessage(string value) : base(value) { }
    }
}
