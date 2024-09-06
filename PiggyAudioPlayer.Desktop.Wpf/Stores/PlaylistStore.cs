using PiggyAudioPlayer.Desktop.Wpf.Models;
using PiggyAudioPlayer.Desktop.Wpf.Services;

namespace PiggyAudioPlayer.Desktop.Wpf.Stores
{
    public class PlaylistStore
    {
        private readonly PlaylistService _playlistService;
        private IEnumerable<AudioFileDto> _playlist;
        private AudioFileDto _currentTrack;

        public PlaylistStore(PlaylistService playlistService)
        {
            _playlistService = playlistService;
            _playlist = _playlistService.GetAllTracks();

            _currentTrack = _playlist.FirstOrDefault();
        }

        public AudioFileDto GetCurrentTrack()
        {
            return _currentTrack;
        }

        public AudioFileDto GetNextTrack()
        {
            return null;
        }

        public AudioFileDto GetPreviousTrack()
        {
            return null;
        }

        public AudioFileDto GetRandomTrack()
        {
            return null;
        }
    }
}
