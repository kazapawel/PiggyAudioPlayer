using System.Windows;

namespace PiggyAudioPlayer.Desktop.Wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // redirects drop event to playlist control so user can drop files anywhere on the application window
            Drop += playlist.OnWindowDrop;

            // playlist control listener
            KeyDown += playlist.OnWindowKeyDown;
        }
    }
}