using System.Collections.ObjectModel;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class PlaylistViewModel : ViewModelBase
    {
        public ObservableCollection<AudioFileViewModel> Playlist { get; set; }

        public PlaylistViewModel()
        {
             
        }

        public AudioFileViewModel GetNextTrack()
        {
            return new AudioFileViewModel();
        }

        public AudioFileViewModel GetRandonTrack()
        {
            return new AudioFileViewModel();
        }
    }
}
