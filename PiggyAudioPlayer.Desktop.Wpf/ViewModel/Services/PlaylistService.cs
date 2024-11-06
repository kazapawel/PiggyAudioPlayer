using PiggyAudioPlayer.Desktop.Wpf.Model.AudioFile;
using PiggyAudioPlayer.Desktop.Wpf.Model.Playlist;
using System.IO;
using TagLibSharpService;
using TagLibSharpService.Models;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModel.Services
{
    public class PlaylistService
    {
        private readonly IPlaylistRepository _playlistRepository;
        private readonly IAudioFileMetadataService _metadataService;

        public PlaylistService(
            IPlaylistRepository playlistRepository,
            IAudioFileMetadataService metadataService
        )
        {
            _playlistRepository = playlistRepository;
            _metadataService = metadataService;    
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
            var response = _metadataService.GetAudioFileMetadata(path);
            return MapToAudioFileDto(response);
        }

        /// <summary>
        ///     Gets single audiofile's metadata asynchronously.
        /// </summary>
        public async Task<AudioFileDto> GetAudioFileByPathAsync(string path)
        {
            var response = await _metadataService.GetAudioFileMetadataAsync(path);
            return MapToAudioFileDto(response);
        }

        /// <summary>
        ///     Gets audiofiles metadata asynchronously.
        /// </summary>
        public async Task<List<AudioFileDto>> GetAudioFilesByPathsAsync(IEnumerable<string> paths)
        {
            var result = new List<AudioFileDto>();

            var responses = await _metadataService.GetMultipleAudioFilesMetadataAsync(paths);
            foreach (var item in responses)
            {
                result.Add(MapToAudioFileDto(item));
                //await Task.Run(() => result.Add(item));
            }

            return result;
            //return await TagLibSharpService.AudioFileService.GetMultipleAudioFilesMetadataAsync(paths);

            //return await _audioFileRepository.GetAudioFilesByPathsAsync(paths);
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
