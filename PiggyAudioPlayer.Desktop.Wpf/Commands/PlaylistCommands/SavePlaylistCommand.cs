using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Models.Playlist;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;
using System.Collections.ObjectModel;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
{
    public class SavePlaylistCommand : CommandBase
    {
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly IPlaylistRepository _playlistRepository;

        public SavePlaylistCommand(
            PlaylistViewModel playlistViewModel,
            IPlaylistRepository playlistRepository
        )
        {
            _playlistViewModel = playlistViewModel;
            _playlistRepository = playlistRepository;
        }

        public override void Execute(object parameter)
        {
            var test2 = AppDomain.CurrentDomain.BaseDirectory;

            var playlist = CreatePlaylist(_playlistViewModel.PlaylistItems);
            _playlistRepository.SavePlaylistAsync("C:/first piggy playlist.txt", playlist); // get path from settings
        }

        private Playlist CreatePlaylist(ObservableCollection<PlaylistItemViewModel> playlistItems)
        {
            var paths = playlistItems.Select(item => item.Path);

            var playlist = new Playlist
            {
                Path = "",
                Name = "my playlist",
                Items = paths.ToArray(),
            };

            return playlist;
        }
    }
}
