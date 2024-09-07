using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;
using PiggyAudioPlayer.Desktop.Wpf.Services;

namespace PiggyAudioPlayer.Desktop.Wpf.Stores
{
    public class PlaylistStore
    {
        private readonly PlaylistService _playlistService;
        private IEnumerable<AudioFile> _playlist;
        private AudioFile _currentTrack;

        public PlaylistStore(PlaylistService playlistService)
        {
            _playlistService = playlistService;
            _playlist = _playlistService.GetAllTracks();

            _currentTrack = _playlist.FirstOrDefault();
        }

        public AudioFile GetCurrentTrack()
        {
            return _currentTrack;
        }

        public AudioFile GetNextTrack()
        {
            return null;
        }

        public AudioFile GetPreviousTrack()
        {
            return null;
        }

        public AudioFile GetRandomTrack()
        {
            return null;
        }
    }
}
