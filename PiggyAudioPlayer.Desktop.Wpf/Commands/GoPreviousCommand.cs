using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands
{
    public class GoPreviousCommand : CommandBase
    {
        private readonly PlaylistManagerViewModel _viewModel;
        private readonly LoadedAudioStore _loadedAudioStore;

        public GoPreviousCommand(
            PlaylistManagerViewModel viewModel,
            LoadedAudioStore loadedAudioStore
        )
        {
            _viewModel = viewModel;
            _loadedAudioStore = loadedAudioStore;
        }

        public override void Execute(object parameter)
        {
            _viewModel.SetPreviousItem();

            if (_viewModel.LoadedItem is not null)
                _loadedAudioStore.AudioPath = _viewModel.LoadedItem.Path;

            //_viewModel.LoadedItem.IsPlaying = true;
        }
    }
}
