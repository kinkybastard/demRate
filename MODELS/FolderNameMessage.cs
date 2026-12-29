using CommunityToolkit.Mvvm.Messaging.Messages;
namespace demRate.MODELS
{
    // Отправка имени папки
    public class FolderNameMessage : ValueChangedMessage<string>
    {
        public FolderNameMessage(string value) : base(value) { }
    }

    // Отправка имени файла
    public class FileNameMessage : ValueChangedMessage<string>
    {
        public FileNameMessage(string value) : base(value) { }
    }

    // Отправка фильтра по звездам
    public class FilterStarsMessage : ValueChangedMessage<int?[]>
    {
        public FilterStarsMessage(int?[] value) : base(value) { }
    }

    // Отправка фильтра по тегам
    public class FilterTagsMessage : ValueChangedMessage<HashSet<string>>
    {
        public FilterTagsMessage(HashSet<string> value) : base(value) { }
    }

    // Отправка списка файлов для воспроизведения
    public class PathsListMessage : ValueChangedMessage<List<string>>
    {
        public PathsListMessage(List<string> value) : base(value) { }
    }

    // Команда возврата из VideoView в FolderContent
    public class ReturnToPageFolderContent;
}
