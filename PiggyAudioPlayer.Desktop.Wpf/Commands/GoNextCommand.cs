using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Models;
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
            _viewModel.SetNextItem();

            if (_viewModel.LoadedItem is null)
                return;
                
            _loadedAudioStore.LoadedAudio = _viewModel.LoadedItem.GetModel();

            //_viewModel.LoadedItem.IsPlaying = true;
        }
    }
}
