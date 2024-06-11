using System.Windows;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class ApplicationViewModel : ViewModelBase
    {
        public AudioPlayerViewModel AudioPlayerViewModel { get; set; }

        // TO DO: host and DI
        public ApplicationViewModel()
        {
            AudioPlayerViewModel = new AudioPlayerViewModel();
            MessageBox.Show("HIt");
        }
    }
}
