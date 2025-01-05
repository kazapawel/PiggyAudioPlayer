using PiggyAudioPlayer.Core.ViewModels;
using System.Windows;

namespace PiggyAudioPlayer.Wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Drop += playlist.OnWindowDrop; // redirects drop event to playlist control so user can drop files anywhere
            KeyDown += playlist.OnWindowKeyDown;
            Closing += playlist.OnWindowClosing;
            Closing += audioPlayer.OnWindowClosing;
        }
    }
}