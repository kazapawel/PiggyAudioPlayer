using PiggyAudioPlayer.Desktop.Wpf.Model.AudioFile;
using PiggyAudioPlayer.Desktop.Wpf.Model.Playlist;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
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
        public AudioFileMetadata GetAudioFileByPath(string path)
        {
            return _audioFileRepository.GetAudioFileByPath(path);
        }

        /// <summary>
        ///     Gets single audiofile's metadata asynchronously.
        /// </summary>
        public async Task<AudioFileMetadata> GetAudioFileByPathAsync(string path)
        {
            return await _audioFileRepository.GetAudioFileByPathAsync(path);
        }

        /// <summary>
        ///     Gets audiofiles metadata asynchronously.
        /// </summary>
        public async Task<List<AudioFileMetadata>> GetAudioFilesByPathsAsync(IEnumerable<string> paths)
        {
            return await _audioFileRepository.GetAudioFilesByPathsAsync(paths);
        }

        #endregion
    }
}
