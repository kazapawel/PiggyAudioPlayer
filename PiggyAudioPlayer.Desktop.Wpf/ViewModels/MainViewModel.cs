using PiggyAudioPlayer.Desktop.Wpf.Commands;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        /// <summary>
        /// 
        /// </summary>
        public AudioPlayerViewModel AudioPlayer { get; set; }

        

        

        // TO DO: host and DI
        public MainViewModel()
        {
            AudioPlayer = new AudioPlayerViewModel();
        }

        

    }
}
