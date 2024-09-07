using PiggyAudioPlayer.Desktop.Wpf.Models.Domain;

namespace PiggyAudioPlayer.Desktop.Wpf.Models.Application
{
    public class PlaylistRepository : IPlaylistRepository
    {
        public Playlist GetPlaylistByPath(string path)
        {
            var paths = TextFileSaver.ImportFromFile(path);
            var tracks = paths.Select((path, index) => TagLibService.CreateAudioFileDto(index, path));

            return new Playlist
            {
                Path = path,
                Items = tracks,
            };
        }

        public void SavePlaylist(Playlist playList)
        {
            throw new NotImplementedException();
        }
    }
}
