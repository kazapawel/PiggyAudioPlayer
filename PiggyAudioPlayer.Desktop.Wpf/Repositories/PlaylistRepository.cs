using PiggyAudioPlayer.Desktop.Wpf.Model.Infrastructure;
using PiggyAudioPlayer.Desktop.Wpf.Models.Playlist;

namespace PiggyAudioPlayer.Desktop.Wpf.Repositories
{
    public class PlaylistRepository : IPlaylistRepository
    {
        public async Task<Playlist> GetPlaylistByPathAsync(string path)
        {
            var paths = await TextFileSaver.ImportFromFileAsync(path);
            var playlist = new Playlist.Playlist { Path = path, Items = paths };

            return playlist;
        }

        public void SavePlaylist(string path, Playlist playlist)
        {
            TextFileSaver.ExportToFile(path, playlist.Items);
        }
    }
}
