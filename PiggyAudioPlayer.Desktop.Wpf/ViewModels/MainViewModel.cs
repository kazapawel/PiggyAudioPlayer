namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public AudioPlayerViewModel AudioPlayer { get; set; }
        public PlaylistManagerViewModel PlaylistManagerViewModel { get; set; }
        public SettingsViewModel SettingsViewModel { get; set; }

        public MainViewModel(
            AudioPlayerViewModel audioPlayerViewModel,
            PlaylistManagerViewModel playlistManagerViewModel,
            SettingsViewModel settingsViewModel
        )
        {
            AudioPlayer = audioPlayerViewModel;
            PlaylistManagerViewModel = playlistManagerViewModel;
            SettingsViewModel = settingsViewModel;
        }
    }
}
