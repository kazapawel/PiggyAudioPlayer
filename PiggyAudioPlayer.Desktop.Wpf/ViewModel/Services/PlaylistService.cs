using PiggyAudioPlayer.Desktop.Wpf.Model.AudioFile;
using PiggyAudioPlayer.Desktop.Wpf.Model.Playlist;
using TagLibSharpService;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModel.Services
{
    public class PlaylistService
    {
        private readonly IPlaylistRepository _playlistRepository;
        private readonly IAudioFileRepository _audioFileRepository;

        public PlaylistService(
            IPlaylistRepository playlistRepository,
            IAudioFileRepository audioFileRepository
        )
        {
            _playlistRepository = playlistRepository;
            _audioFileRepository = audioFileRepository;
        }

        #region Playlist

        public Playlist GetPlaylistByPath(string path)
        {
            return _playlistRepository.GetPlaylistByPath(path);
        }

        public void SavePlaylist(string path, Playlist playlist)
        {
            _playlistRepository.SavePlaylist(path, playlist);
        }

        #endregion
        #region AudioFileMetadata

        /// <summary>
        ///     Gets audio file's metadata.
        /// </summary>
        public AudioFileDto GetAudioFileByPath(string path)
        {
            return _audioFileRepository.GetAudioFileByPath(path);
        }

        /// <summary>
        ///     Gets single audiofile's metadata asynchronously.
        /// </summary>
        public async Task<AudioFileDto> GetAudioFileByPathAsync(string path)
        {
            return await _audioFileRepository.GetAudioFileByPathAsync(path);
        }

        /// <summary>
        ///     Gets audiofiles metadata asynchronously.
        /// </summary>
        public async Task<List<AudioFileDto>> GetAudioFilesByPathsAsync(IEnumerable<string> paths)
        {
            var result = new List<AudioFileDto>();

            var metadata = await TagLibSharpService.AudioFileService.GetMultipleAudioFilesMetadataAsync(paths);
            foreach(var item in metadata)
            {
                result.Add(MapToAudioFileDto(item));
                //await Task.Run(() => result.Add(item));
            }

            return result;
            //return await TagLibSharpService.AudioFileService.GetMultipleAudioFilesMetadataAsync(paths);

            //return await _audioFileRepository.GetAudioFilesByPathsAsync(paths);
        }

        private AudioFileDto MapToAudioFileDto(AudioFileServiceResponse response)
        {
            //var fileName = Path.GetFileName(path);
            var result = new AudioFileMetadata(
            path: response.Metadata.Path,
            fileName: fileName,
            title: tags?.Tag.Title ?? fileName,
            artist: tags?.Tag.Performers.Length > 0 ? tags?.Tag.Performers[0] : null,
            album: tags?.Tag.Album,
            duration: tags != null ? tags.Properties.Duration : TimeSpan.Zero,
                description: tags?.Properties.Description,
            audioChannels: tags != null ? tags.Properties.AudioChannels : 0,
            audioSampleRate: tags != null ? tags.Properties.AudioSampleRate : 0,
                bitsPerSample: tags != null ? tags.Properties.BitsPerSample == 0 ? tags.Properties.AudioBitrate : tags.Properties.BitsPerSample : 0
            );
        }

        #endregion
    }
}
