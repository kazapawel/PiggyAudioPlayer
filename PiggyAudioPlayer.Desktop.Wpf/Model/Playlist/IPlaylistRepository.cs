namespace PiggyAudioPlayer.Desktop.Wpf.Model.Playlist
{
    public interface IPlaylistRepository
    {
        Playlist GetPlaylistByPath(string path);
        void SavePlaylist(string path, Playlist playList);
    }
}
