using PiggyAudioPlayer.Desktop.Wpf.Models.Application;
using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class PlaylistService
    {
        private readonly PlaylistRepository _playlistRepository;
        private Playlist _playlist;
        private AudioFile _currentTrack;

        public PlaylistService(PlaylistRepository playlistRepository)
        {
            _playlistRepository = playlistRepository;
            _playlist = _playlistRepository.GetPlaylistByPath("C:/first piggy playlist.txt");

            _currentTrack = _playlist.Items.FirstOrDefault();
        }

        public IEnumerable<AudioFile> GetPlaylistItems()
        {
            return _playlist.Items;
        }

        public AudioFile GetCurrentTrack()
        {
            return _currentTrack;
        }

        public AudioFile GetNextTrack()
        {
            return null;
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
