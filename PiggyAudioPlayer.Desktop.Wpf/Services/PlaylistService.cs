using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;
using System.Windows.Media;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class PlaylistService
    {
        private readonly IPlaylistRepository _playlistRepository;
        private readonly IAudioFileRepository _audioFileRepository;
        //private readonly Playlist _playlist;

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

        public void SavePlaylist(Playlist playlist)
        {
            _playlistRepository.SavePlaylist(playlist);
        }

        public AudioFileMetadata GetAudioFileByPath(string path)
        {
            return _audioFileRepository.GetAudioFileByPath(path);
        }
    }
}
