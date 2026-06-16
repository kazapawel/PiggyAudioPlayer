using PiggyAudioPlayer.Core.Models;

namespace PiggyAudioPlayer.Core.Abstractions
{
    public interface IPlaylistRepository
    {
        Task<Playlist> GetPlaylistByPathAsync(string path);
        Task SavePlaylistAsync(Playlist playList);
        void SavePlaylist(Playlist playList);
    }
}
