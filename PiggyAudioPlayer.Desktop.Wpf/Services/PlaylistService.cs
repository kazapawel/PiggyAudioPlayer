using PiggyAudioPlayer.Desktop.Wpf.Models;
using PiggyAudioPlayer.Desktop.Wpf.Models.Application;
using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    /// <summary>
    /// 
    /// </summary>
    public class PlaylistService
    {
        private readonly PlaylistRepository _playlistRepository;

        public PlaylistService()
        {
            _playlistRepository = new PlaylistRepository(); // TO DO: for now not DI
        }

        public Playlist GetPlaylist(string path)
        {
            return _playlistRepository.GetPlaylistByPath(path);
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
