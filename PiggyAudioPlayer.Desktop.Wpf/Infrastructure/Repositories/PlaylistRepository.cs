using PiggyAudioPlayer.Desktop.Wpf.Models.Playlist;

namespace PiggyAudioPlayer.Desktop.Wpf.Infrastructure.Repositories
{
    public class PlaylistRepository : IPlaylistRepository
    {
        private readonly IFIleSaver _fileSaver;

        public PlaylistRepository(IFIleSaver fileSaver)
        {
            _fileSaver = fileSaver;
        }

        public async Task<Playlist> GetPlaylistByPathAsync(string path)
        {
            var paths = await _fileSaver.ImportFromFileAsync(path);
            var playlist = new Playlist { Path = path, Items = paths };

            return playlist;
        }

        public async Task SavePlaylistAsync(string path, Playlist playlist)
        {
            await _fileSaver.ExportToFileAsync(path, playlist.Items);
        }
    }
}
