using PiggyAudioPlayer.Core.ViewModels.Base;

namespace PiggyAudioPlayer.Core.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public AudioPlayerViewModel AudioPlayerViewModel { get; set; }
        public PlaylistViewModel PlaylistViewModel { get; set; }
        public AudioFileDetailsViewModel AudioFileDetailsViewModel { get; set; }

        public MainViewModel(
            AudioPlayerViewModel audioPlayerViewModel,
            PlaylistViewModel playlistViewModel,
            AudioFileDetailsViewModel audioFileDetailsViewModel
        )
        {
            AudioPlayerViewModel = audioPlayerViewModel;
            PlaylistViewModel = playlistViewModel;
            AudioFileDetailsViewModel = audioFileDetailsViewModel;
        }
    }
}
