namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public AudioPlayerViewModel AudioPlayerViewModel { get; set; }
        public PlaylistManagerViewModel PlaylistManagerViewModel { get; set; }
        public SettingsViewModel SettingsViewModel { get; set; }

        public MainViewModel(
            AudioPlayerViewModel audioPlayerViewModel,
            PlaylistManagerViewModel playlistManagerViewModel,
            SettingsViewModel settingsViewModel
        )
        {
            AudioPlayerViewModel = audioPlayerViewModel;
            PlaylistManagerViewModel = playlistManagerViewModel;
            SettingsViewModel = settingsViewModel;
        }
    }
}
