using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
{
    public class LoadPlaylistCommand : CommandBase
    {
        private readonly PlaylistViewModel _viewModel;
        private readonly PlaylistService _playlistService;

        public LoadPlaylistCommand(
            PlaylistViewModel viewModel, 
            PlaylistService playlistService, 
            AudioProviderStore loadedTrackStore
        )
        {
            _viewModel = viewModel;
            _playlistService = playlistService;
        }

        /// <summary>
        ///     It will be async method.
        /// </summary>
        public override void Execute(object parameter)
        {
            foreach (var item in _playlistService.GetPlaylistByPath("C:/first piggy playlist.txt"))
            {
                _viewModel.PlaylistItems.Add(new PlaylistItemViewModel(item));
            }
        }
    }
}
