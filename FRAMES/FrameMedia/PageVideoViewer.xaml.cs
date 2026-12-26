using demRate.LOGIC.FrameMedia;
using LibVLCSharp.Shared;
using System.Windows;
using System.Windows.Controls;

namespace demRate.FRAMES.FrameMedia
{
    public partial class PageVideoViewer : UserControl
    {
        private readonly PageVideoViewerVM pageVideoViewerVM = new();

        public LibVLC _libVLC { get; }
        public MediaPlayer _mediaPlayer { get; }
        private string _videoPath = string.Empty;
        public string VideoPath
        {
            get => _videoPath;
            set
            {
                _videoPath = value;
            }
        }

        public PageVideoViewer()
        {
            InitializeComponent();

            DataContext = pageVideoViewerVM;

            _libVLC = new LibVLC();
            _mediaPlayer = new MediaPlayer(_libVLC);

            Loaded += Page_Loaded;
        }

        public void SetVideoPath(string path)
        {
            VideoPath = path;
        }

        public void StopVideo()
        {
            _mediaPlayer.Stop();
            _mediaPlayer.Media?.Dispose();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (VideoPath != null)
            {
                VideoView.MediaPlayer = _mediaPlayer;
                _mediaPlayer.Play(new Media(_libVLC, new Uri(VideoPath)));
            }
        }
    }
}
