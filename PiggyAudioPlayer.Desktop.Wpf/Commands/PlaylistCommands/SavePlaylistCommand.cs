using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Models.Playlist;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.UserSettings;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;
using System.Collections.ObjectModel;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
{
    public class SavePlaylistCommand : CommandBase
    {
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly PlaylistService _playlistService;

        public SavePlaylistCommand(
            PlaylistViewModel playlistViewModel,
            PlaylistService playlistService
        )
        {
            _playlistViewModel = playlistViewModel;
            _playlistService = playlistService;
        }

        public override void Execute(object parameter)
        {
            var playlist = CreatePlaylist(_playlistViewModel.PlaylistItems);
            _playlistService.SavePlaylist("C:/first piggy playlist.txt", playlist); // get path from settings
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
