using PiggyAudioPlayer.Desktop.Wpf.Models.Application;
using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class PlaylistService
    {
        private readonly PlaylistRepository _playlistRepository;
        private Playlist _playlist;
        private AudioFile _currentTrack;

        private int _currentIndex; // current item index cached

        public event Action GetNextTrackEvent;
        public event Action LoadTrackEvent;


        public PlaylistService(PlaylistRepository playlistRepository)
        {
            _playlistRepository = playlistRepository;
            _playlist = _playlistRepository.GetPlaylistByPath("C:/first piggy playlist.txt");

            _currentTrack = _playlist.Items.FirstOrDefault();
        }

        public void GetNextTrackPublish()
        {
            GetNextTrackEvent?.Invoke();
        }

        public void LoadTrackEventPublish()
        {
            LoadTrackEvent?.Invoke();
        }




        public IEnumerable<AudioFile> GetPlaylistItems()
        {
            return _playlist.Items;
        }

        public AudioFile GetCurrentTrack()
        {
            if(_currentTrack is null)
            {

            }

            return _currentTrack;
        }
        
        public AudioFile GetNextTrack()
        {
            return null;
            
            // check if playlist has any elements
            /* old
            _currentIndex++;

            _currentTrack = _currentIndex < _playlist.Items.Count()
                ? _playlist.Items?.ElementAt(_currentIndex)
                : null;

            return _currentTrack;*/
        }

        public AudioFile GetPreviousTrack()
        {
            return null;
        }

        public AudioFile GetRandomTrack()
        {
            return null;
        }

        //    public PlaylistItemViewModel GetNextItem()
        //    {
        //        var nextIndex = CurrentPlaylist.IndexOf(LoadedItem) + 1;

        //        var loadedItem = nextIndex < CurrentPlaylist.Count
        //            ? CurrentPlaylist[nextIndex]
        //            : null;

        //        return loadedItem;
        //    }

        //    public PlaylistItemViewModel GetPreviousItem()
        //    {
        //        var nextIndex = CurrentPlaylist.IndexOf(LoadedItem) - 1;

        //        var loadedItem = nextIndex >= 0
        //            ? CurrentPlaylist[nextIndex]
        //            : null;

        //        return loadedItem;
        //    }

        //    public void SetRandomItem()
        //    {

        //    }
    }
}
