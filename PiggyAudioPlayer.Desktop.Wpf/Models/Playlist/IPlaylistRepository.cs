namespace PiggyAudioPlayer.Desktop.Wpf.Models.Playlist
{
    public interface IPlaylistRepository
    {
        Task<Playlist> GetPlaylistByPathAsync(string path);
        Task SavePlaylistAsync(string path, Playlist playList);
    }
}
