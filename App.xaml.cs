using CommunityToolkit.Mvvm.Messaging;
using System.Windows;

namespace demRate
{
    public partial class App : Application
    {
        public static IMessenger Messenger { get; } = WeakReferenceMessenger.Default;
    }
}
