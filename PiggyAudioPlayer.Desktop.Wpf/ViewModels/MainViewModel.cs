namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public AudioPlayerViewModel AudioPlayer { get; set; }

        public MainViewModel(AudioPlayerViewModel audioPlayerViewModel)
        {
            AudioPlayer = audioPlayerViewModel;
        }
    }
}
