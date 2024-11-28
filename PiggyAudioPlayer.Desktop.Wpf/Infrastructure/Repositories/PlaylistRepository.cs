using PiggyAudioPlayer.Desktop.Wpf.Models.Playlist;
using System.IO;

namespace PiggyAudioPlayer.Desktop.Wpf.Infrastructure.Repositories
{
    public class PlaylistRepository : IPlaylistRepository
    {
        public async Task<Playlist> GetPlaylistByPathAsync(string path)
        {
            var paths = File.Exists(path) ? await File.ReadAllLinesAsync(path) : [];
            var playlist = new Playlist { Path = path, Items = paths };

            return playlist;
        }

        public async Task SavePlaylistAsync(string path, Playlist playlist)
        {
            await File.WriteAllLinesAsync(path, playlist.Items);
        }
    }
}
