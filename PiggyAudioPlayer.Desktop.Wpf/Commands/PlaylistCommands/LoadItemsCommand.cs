using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
{
    public class LoadItemsCommand : CommandBase
    {
        private readonly PlaylistViewModel _viewModel;
        private readonly PlaylistService _playlistService;
        private readonly AudioProviderStore _loadedTrackStore;

        public LoadItemsCommand(
            PlaylistViewModel viewModel, 
            PlaylistService playlistService, 
            AudioProviderStore loadedTrackStore
        )
        {
            _viewModel = viewModel;
            _playlistService = playlistService;
            _loadedTrackStore = loadedTrackStore;
        }

        /// <summary>
        ///     It will be async method.
        /// </summary>
        public override void Execute(object parameter)
        {
            foreach (var item in _playlistService.GetPlaylistItems())
            {
                _viewModel.PlaylistItems.Add(new PlaylistItemViewModel(item));
            }

            // set first track as loaded
            _viewModel.LoadedItem = _viewModel.PlaylistItems.FirstOrDefault();
            _loadedTrackStore.LoadedAudioPath = _viewModel.LoadedItem.Path;
        }
    }
}
