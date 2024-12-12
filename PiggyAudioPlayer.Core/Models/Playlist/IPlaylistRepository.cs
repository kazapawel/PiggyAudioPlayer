namespace PiggyAudioPlayer.Core.Models.Playlist
{
    public interface IPlaylistRepository
    {
        Task<Playlist> GetPlaylistByPathAsync(string path);
        Task SavePlaylistAsync(Playlist playList);
        void SavePlaylist(Playlist playList);
    }
}
