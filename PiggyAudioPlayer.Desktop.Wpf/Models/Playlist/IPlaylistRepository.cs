namespace PiggyAudioPlayer.Desktop.Wpf.Models.Playlist
{
    public interface IPlaylistRepository
    {
        Task<Playlist> GetPlaylistByPathAsync(string path);
        void SavePlaylist(string path, Playlist playList);
    }
}
