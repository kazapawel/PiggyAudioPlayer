using PiggyAudioPlayer.Desktop.Wpf.Models;
using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;
using TagLib;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    /// <summary>
    /// Transforms audio paths (string and id from playlist) into dtos using TagLib.
    /// </summary>
    public class PlaylistService
    {
        private readonly AudioFileRepository _audioFileRepository;

        public PlaylistService()
        {
            _audioFileRepository = new AudioFileRepository(); // for now
        }

        public IEnumerable<AudioFile> GetAllTracks()
        {
            return _audioFileRepository.GetAll().Select(CreateAudioFileDto);
        }

        public void SaveAllTracks(IEnumerable<AudioFile> tracks)
        {

            throw new NotImplementedException();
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
