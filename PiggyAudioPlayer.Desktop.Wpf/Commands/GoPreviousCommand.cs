using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands
{
    public class GoPreviousCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;

        public GoPreviousCommand(AudioPlayerViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object parameter)
        {
            // stops audio
            //if (_viewModel.AudioPlayerState != AudioPlayerState.Stopped)
            //{
            //    _viewModel.PlaylistViewModel.LoadedItem.IsPlaying = false;
            //    _viewModel._audioPlayerService.StopAudio();
            //    _viewModel.StopTimer();
            //    _viewModel.AudioPlayerState = AudioPlayerState.Stopped;
            //}

            //// load new track
            //if (_viewModel.ShuffleOn)
            //    _viewModel.PlaylistViewModel.SetRandomItem();
            //else
            //    _viewModel.PlaylistViewModel.SetPreviousItem();

            //// TO DO: temporary solution
            //if (_viewModel.PlaylistViewModel.LoadedItem is null)
            //    return;

            //_viewModel.PlaylistViewModel.LoadedItem.IsPlaying = true;

            //_viewModel._audioPlayerService.PlayAudio(_viewModel.PlaylistViewModel.LoadedItem.Path);
            //_viewModel.StartTimer();
            //_viewModel.AudioPlayerState = AudioPlayerState.Playing;
        }
    }
}
