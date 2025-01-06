using PiggyAudioPlayer.Core.ViewModels.Base;

namespace PiggyAudioPlayer.Core.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public AudioPlayerViewModel AudioPlayerViewModel { get; set; }
        public PlaylistViewModel PlaylistViewModel { get; set; }
        public AudioFileViewModel AudioFileViewModel { get; set; }
        public SettingsViewModel SettingsViewModel { get; set; }

        public MainViewModel(
            AudioPlayerViewModel audioPlayerViewModel,
            PlaylistViewModel playlistViewModel,
            AudioFileViewModel trackFileInfoViewModel,
            SettingsViewModel settingsViewModel
        )
        {
            AudioPlayerViewModel = audioPlayerViewModel;
            PlaylistViewModel = playlistViewModel;
            SettingsViewModel = settingsViewModel;
            AudioFileViewModel = trackFileInfoViewModel;
        }
    }
}
