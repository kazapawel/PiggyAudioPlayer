using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands
{
    public class PlayPauseAudioCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;

        public PlayPauseAudioCommand(AudioPlayerViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object parameter)
        {
            if (_viewModel.AudioPlayerState == AudioPlayerState.Playing)
            {
                _viewModel.AudioPlayerState = AudioPlayerState.Paused;
                _viewModel._audioPlayerService.PauseAudio();
                _viewModel.StopTimer();
            }
            else
            {
                _viewModel.AudioPlayerState = AudioPlayerState.Playing;
                _viewModel._audioPlayerService.PlayAudio();
                _viewModel.StartTimer();
            }
        }
    }
}
