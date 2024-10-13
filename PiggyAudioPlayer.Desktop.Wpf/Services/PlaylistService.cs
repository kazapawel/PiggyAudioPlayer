using PiggyAudioPlayer.Desktop.Wpf.Models.Application;
using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class PlaylistService
    {
        private readonly PlaylistRepository _playlistRepository;
        private readonly Playlist _playlist;

        public PlaylistService(PlaylistRepository playlistRepository)
        {
            _playlistRepository = playlistRepository;
            _playlist = _playlistRepository.GetPlaylistByPath("C:/first piggy playlist.txt");
        }

        public IEnumerable<AudioFile> GetPlaylistItems()
        {
            return _playlist.Items;
        }
    }
}
