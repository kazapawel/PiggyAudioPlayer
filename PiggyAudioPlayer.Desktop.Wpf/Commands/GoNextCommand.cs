using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands
{
    public class GoNextCommand : CommandBase
    {
        private readonly PlaylistManagerViewModel _viewModel;
        private readonly LoadedAudioStore _loadedAudioStore;

        public GoNextCommand(
            PlaylistManagerViewModel viewModel, 
            LoadedAudioStore loadedAudioStore
        )
        {
            _viewModel = viewModel;
            _loadedAudioStore = loadedAudioStore;
        }

        public override void Execute(object parameter)
        {
            //_viewModel.LoadedItem.IsPlaying = false; // i dont think it should be here but i dont have better idea for now

            var loadedItem  = _viewModel.GetNextItem();
            loadedItem

            if (_viewModel.LoadedItem is not null)
                _loadedAudioStore.AudioPath = loadedItem.Path;

            //_viewModel.LoadedItem.IsPlaying = true;
        }
    }
}
