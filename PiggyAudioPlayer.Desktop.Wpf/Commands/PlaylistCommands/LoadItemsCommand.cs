using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;
using System.Collections.ObjectModel;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
{
    public class LoadItemsCommand : CommandBase
    {
        private readonly PlaylistViewModel _viewModel;
        private readonly PlaylistService _playlistService;

        public LoadItemsCommand(PlaylistViewModel viewModel, PlaylistService playlistService)
        {
            _viewModel = viewModel;
            _playlistService = playlistService;
        }

        public override void Execute(object parameter)
        {
            //PlaylistItems = new ObservableCollection<PlaylistItemViewModel>();
            foreach (var item in _playlistService.GetPlaylistItems())
            {
                _viewModel.PlaylistItems.Add(new PlaylistItemViewModel(item));
            }
        }
    }
}
