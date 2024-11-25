using PiggyAudioPlayer.Desktop.Wpf.Models.AudioFileMetadata;
using PiggyAudioPlayer.Desktop.Wpf.Models.Playlist;
using System.IO;
using TagLibSharpService.Models;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class PlaylistService
    {
        private readonly IPlaylistRepository _playlistRepository;
        private readonly IAudioFileMetadataRepository _metadataRepository;

        public PlaylistService(
            IPlaylistRepository playlistRepository,
            IAudioFileMetadataRepository metadataRepository
        )
        {
            _playlistRepository = playlistRepository;
            _metadataRepository = metadataRepository;
        }

        #region Playlist

        public async Task<Playlist> GetPlaylistByPathAsync(string path)
        {
            return await _playlistRepository.GetPlaylistByPathAsync(path);
        }

        public void SavePlaylist(string path, Playlist playlist)
        {
            _playlistRepository.SavePlaylist(path, playlist);
        }

        #endregion
        #region AudioFileMetadata

        /// <summary>
        ///     Gets single audiofile's metadata asynchronously.
        /// </summary>
        public async Task<AudioFileDto> GetAudioFileByPathAsync(string path)
        {
            try
            {
                var response = await _metadataRepository.GetAudioFileMetadataAsync(path);
                return MapToAudioFileDto(response);
            }
            catch (Exception e)
            {

                throw;
            }
        }

        /// <summary>
        ///     Gets audiofiles metadata asynchronously.
        /// </summary>
        public async Task<List<AudioFileDto>> GetAudioFilesByPathsAsync(IEnumerable<string> paths)
        {
            var result = new List<AudioFileDto>();

            var responses = await _metadataRepository.GetMultipleAudioFilesMetadataAsync(paths);
            foreach (var item in responses)
            {
                result.Add(MapToAudioFileDto(item));
                //await Task.Run(() => result.Add(MapToAudioFileDto(item)));
            }

            return result;
        }

        private AudioFileDto MapToAudioFileDto(AudioFileMetadataServiceResponse response)
        {
            var fileName = response.Ok ? response.AudioFileMetadata.FileName : Path.GetFileName(response.Path);

            var result = new AudioFileDto(
                path: response.Path,
                fileName: fileName,
                title: response.Ok ? response.AudioFileMetadata.Title : null,
                artist: response.Ok ? response.AudioFileMetadata.Artist : null,
                album: response.Ok ? response.AudioFileMetadata.Album : null,
                duration: response.Ok ? response.AudioFileMetadata.Duration : TimeSpan.Zero,
                description: response.Ok ? response.AudioFileMetadata.Description : null,
                audioChannels: response.Ok ? response.AudioFileMetadata.AudioChannels : 0,
                audioSampleRate: response.Ok ? response.AudioFileMetadata.AudioSampleRate : 0,
                audioBitrate: response.Ok ? response.AudioFileMetadata.AudioBitrate : 0,
                bitsPerSample: response.Ok ? response.AudioFileMetadata.BitsPerSample : 0,
                isCorrupted: !response.Ok
            );

            return result;
        }

        #endregion
    }
}
