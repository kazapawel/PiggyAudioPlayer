using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands
{
    public class GoNextCommand : CommandBase
    {
        private readonly PlaylistManagerViewModel _viewModel;
        private readonly LoadedAudioService _loadedAudioStore;

        public GoNextCommand(
            PlaylistManagerViewModel viewModel, 
            LoadedAudioService loadedAudioStore
        )
        {
            _viewModel = viewModel;
            _loadedAudioStore = loadedAudioStore;
        }

        public override void Execute(object parameter)
        {
            _viewModel.SetNextItem();

            if(_viewModel.LoadedItem is not null)
                _loadedAudioStore.LoadAudio(_viewModel.LoadedItem.Path);

            //_viewModel.LoadedItem.IsPlaying = true;
        }
    }
}
