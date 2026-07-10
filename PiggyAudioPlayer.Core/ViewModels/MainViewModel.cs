using PiggyAudioPlayer.Core.ViewModels.Base;

namespace PiggyAudioPlayer.Core.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public AudioPlayerViewModel AudioPlayerViewModel { get; set; }
        public PlaylistViewModel PlaylistViewModel { get; set; }
        public AudioFileDetailsViewModel AudioFileDetailsViewModel { get; set; }
        public SettingsViewModel SettingsViewModel { get; set; }

        public MainViewModel(
            AudioPlayerViewModel audioPlayerViewModel,
            PlaylistViewModel playlistViewModel,
            AudioFileDetailsViewModel audioFileDetailsViewModel,
            SettingsViewModel settingsViewModel
        )
        {
            AudioPlayerViewModel = audioPlayerViewModel;
            PlaylistViewModel = playlistViewModel;
            SettingsViewModel = settingsViewModel;
            AudioFileDetailsViewModel = audioFileDetailsViewModel;
        }
    }
}
