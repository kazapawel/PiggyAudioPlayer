using PiggyAudioPlayer.Core.Models.Playlist;

namespace PiggyAudioPlayer.Core.Infrastructure.Repositories
{
    public class PlaylistRepository : IPlaylistRepository
    {
        public async Task<Playlist> GetPlaylistByPathAsync(string path)
        {
            var paths = File.Exists(path) ? await File.ReadAllLinesAsync(path) : [];
            var playlist = new Playlist { Path = path, Items = paths };

            return playlist;
        }

        public async Task SavePlaylistAsync(Playlist playlist)
        {
            await File.WriteAllLinesAsync(playlist.Path, playlist.Items);
        }
    }
}
