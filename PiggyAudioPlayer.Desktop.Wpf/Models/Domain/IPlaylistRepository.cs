namespace PiggyAudioPlayer.Desktop.Wpf.Models.Domain
{
    public interface IPlaylistRepository
    {
        Playlist GetPlaylistByPath(string path);
        void SavePlaylist(string path, Playlist playList);
    }
}
