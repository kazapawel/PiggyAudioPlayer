using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class StopAudioCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;

        public StopAudioCommand(AudioPlayerViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object parameter)
        {
            if (_viewModel.AudioPlayerState == AudioPlayerState.Stopped)
                return;

            //_viewModel.PlaylistViewModel.LoadedItem.IsPlaying = false;

            _viewModel._audioPlayerService.StopAudio();
            _viewModel.StopTimer();
            _viewModel.AudioPlayerState = AudioPlayerState.Stopped;
        }
    }
}
