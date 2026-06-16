using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Models;

namespace PiggyAudioPlayer.Infrastructure
{
    public class PlaylistRepository : IPlaylistRepository
    {
        public async Task<Playlist> GetPlaylistByPathAsync(string path)
        {
            var paths = File.Exists(path) ? await File.ReadAllLinesAsync(path) : [];
            var playlist = new Playlist { Path = path, Items = paths };

            return playlist;
        }

        public void SavePlaylist(Playlist playList)
        {
            File.WriteAllLines(playList.Path, playList.Items);
        }

        public async Task SavePlaylistAsync(Playlist playlist)
        {
            await File.WriteAllLinesAsync(playlist.Path, playlist.Items);
        }
    }
}
