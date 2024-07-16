using System.Collections.ObjectModel;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class PlaylistViewModel : ViewModelBase
    {
        public ObservableCollection<PlaylistItemViewModel> Playlist { get; set; }

        public PlaylistViewModel()
        {

        }

        public PlaylistItemViewModel GetNextTrack()
        {
            return new PlaylistItemViewModel
            {
                Path = "C:/mos.mp3",
            };
        }

        public PlaylistItemViewModel GetPreviousTrack()
        {
            return new PlaylistItemViewModel
            {
                Path = "C:/Do De Te.mp3",
            };
        }

        public PlaylistItemViewModel GetRandomTrack()
        {
            return new PlaylistItemViewModel
            {
                Path = "C:/Blu Mar Ten.mp3",
            };
        }
    }
}
