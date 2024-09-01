using PiggyAudioPlayer.Desktop.Wpf.Models;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class PlaylistManagerService
    {
        private readonly PlaylistRepositoryTest _playlistRepository;
        private readonly LoadedAudioStore _loadedAudioStore;
        private readonly AudioPlayerEventService _audioPlayerEventService;

        /// <summary>
        ///     Item selected from all tracks from all playlists.
        /// </summary>
        public PlaylistItemViewModel LoadedItem { get; set; }

        public PlaylistManagerService(
            PlaylistRepositoryTest playlistRepository,
            LoadedAudioStore loadedAudioStore,
            AudioPlayerEventService audioPlayerEventService
        )
        {
            _playlistRepository = playlistRepository;
            _loadedAudioStore = loadedAudioStore;
            _audioPlayerEventService = audioPlayerEventService;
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
