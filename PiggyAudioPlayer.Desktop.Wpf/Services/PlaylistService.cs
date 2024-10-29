using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;
using System.Linq.Expressions;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class PlaylistService
    {
        private readonly IPlaylistRepository _playlistRepository;
        private readonly IAudioFileRepository _audioFileRepository;

        public PlaylistService(
            IPlaylistRepository playlistRepository,
            IAudioFileRepository audioFileRepository)
        {
            _playlistRepository = playlistRepository;
            _audioFileRepository = audioFileRepository;
        }

        public Playlist GetPlaylistByPath(string path)
        {
            return _playlistRepository.GetPlaylistByPath(path);
        }

        public void SavePlaylist(string path, Playlist playlist)
        {
            _playlistRepository.SavePlaylist(path, playlist);
        }

        public AudioFileMetadata GetAudioFileByPath(string path)
        {
            return _audioFileRepository.GetAudioFileByPath(path);
        }

        public async Task<AudioFileMetadata> GetAudioFileByPathAsync(string path)
        {
            return await _audioFileRepository.GetAudioFileByPathAsync(path);
        }

        public async Task<List<AudioFileMetadata>> GetAudioFilesByPathsAsync(IEnumerable<string> paths)
        {
            throw new NotImplementedException();
            //return await _audioFileRepository.GetAudioFilesByPathsAsync(paths);
        }
    } 
}
