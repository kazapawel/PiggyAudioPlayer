using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class PlaylistManagerService
    {
        private readonly AudioTrackService _playlistRepository;

        /// <summary>
        ///     Item selected from all tracks from all playlists.
        /// </summary>
        public PlaylistItemViewModel LoadedItem { get; set; }

        public PlaylistManagerService(
            AudioTrackService playlistRepository
        )
        {
            _playlistRepository = playlistRepository;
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
