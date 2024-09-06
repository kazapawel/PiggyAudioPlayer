using PiggyAudioPlayer.Desktop.Wpf.Models;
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

        public IEnumerable<AudioFileDto> GetAllTracks()
        {
            return _audioFileRepository.GetAll().Select(CreateAudioFileDto);
        }

        public void SaveAllTracks(IEnumerable<AudioFileDto> tracks)
        {
            throw new NotImplementedException();
        }

        // quick and dirty...
        private AudioFileDto CreateAudioFileDto(KeyValuePair<int, string> item)
        {
            string errorMessage = null;
            string exceptionName = null;
            var isCorrupted = false;
            File tags = null;

            var fileName = System.IO.Path.GetFileName(item.Value);

            // creates TagLib instance
            try
            {
                tags = File.Create(item.Value);
            }
            catch (Exception e)
            {
                // info about file corruption
                errorMessage = e.Message;
                exceptionName = e.GetType().FullName;
                isCorrupted = true;
            }

            // TO DO: throw IsCorruptedException with error message and then add them to viewmodel
            // TO DO: not like this...
            var audioFileDto = new AudioFileDto(
                id: item.Key,
                path: item.Value,
                fileName: fileName,
                isCorrupted: isCorrupted,
                title: tags?.Tag.Title,
                artist: tags?.Tag.Performers.Length > 0 ? tags?.Tag.Performers[0] : null,
                album: tags?.Tag.Album,
                duration: tags != null ? tags.Properties.Duration : TimeSpan.Zero,
                description: tags?.Properties.Description,
                audioChannels: tags != null ? tags.Properties.AudioChannels : 0,
                audioSampleRate: tags != null ? tags.Properties.AudioSampleRate : 0,
                bitsPerSample: tags != null ? tags.Properties.BitsPerSample == 0 ? tags.Properties.AudioBitrate : tags.Properties.BitsPerSample : 0,
                errorMessage: errorMessage,
                exceptionName: exceptionName
            );

            //var audioFileDto = new AudioFileDto(
            //    id: item.Key,
            //    path: item.Value,
            //    fileName: fileName,
            //    isCorrupted: isCorrupted,
            //    title: tags != null ? tags.Tag.Title : fileName,
            //    artist: tags != null ? tags.Tag.Performers.Length > 0 ? tags.Tag.Performers[0] : string.Empty : exceptionName,
            //    album: tags != null ? tags.Tag.Album : string.Empty,
            //    duration: tags != null ? tags.Properties.Duration : TimeSpan.Zero,
            //    description: tags != null ? tags.Properties.Description : errorMessage,
            //    audioChannels: tags != null ? tags.Properties.AudioChannels : 0,
            //    audioSampleRate: tags != null ? tags.Properties.AudioSampleRate : 0,
            //    bitsPerSample: tags != null ? tags.Properties.BitsPerSample == 0 ? tags.Properties.AudioBitrate : tags.Properties.BitsPerSample : 0
            //);

            return audioFileDto;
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
