using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;

namespace PiggyAudioPlayer.Desktop.Wpf.Models.Application
{
    public class PlaylistRepository : IPlaylistRepository
    {
        public Playlist GetPlaylistByPath(string path)
        {
            var paths = TextFileSaver.ImportFromFile(path);
            var playlist = new Playlist { Path = path, Items = paths };

            return playlist;
        }

        public void SavePlaylist(string path, Playlist playlist)
        {
            TextFileSaver.ExportToFile(path, playlist.Items);
        }
    }
}
