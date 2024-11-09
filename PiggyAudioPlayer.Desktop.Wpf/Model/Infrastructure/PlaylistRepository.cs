using PiggyAudioPlayer.Desktop.Wpf.Model.Playlist;

namespace PiggyAudioPlayer.Desktop.Wpf.Model.Infrastructure
{
    public class PlaylistRepository : IPlaylistRepository
    {
        public Playlist.Playlist GetPlaylistByPath(string path)
        {
            var paths = TextFileSaver.ImportFromFile(path);
            var playlist = new Playlist.Playlist { Path = path, Items = paths };

            return playlist;
        }

        public async Task<Playlist.Playlist> GetPlaylistByPathAsync(string path)
        {
            var paths = await TextFileSaver.ImportFromFileAsync(path);
            var playlist = new Playlist.Playlist { Path = path, Items = paths };

            return playlist;
        }

        public void SavePlaylist(string path, Playlist.Playlist playlist)
        {
            TextFileSaver.ExportToFile(path, playlist.Items);
        }
    }
}
