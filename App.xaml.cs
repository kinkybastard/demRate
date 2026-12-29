using CommunityToolkit.Mvvm.Messaging;
using demRate.MODELS;
using System.Windows;

namespace demRate
{
    public partial class App : Application
    {
        public static IMessenger Messenger { get; } = WeakReferenceMessenger.Default;
        
    }
}
