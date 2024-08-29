using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class StopAudioCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;
        private readonly AudioPlayerEventService _audioPlayerEventService;

        public StopAudioCommand(AudioPlayerViewModel viewModel, AudioPlayerEventService audioPlayerEventService)
        {
            _viewModel = viewModel;
            _audioPlayerEventService = audioPlayerEventService;
        }

        public override void Execute(object parameter)
        {
            if (_viewModel.AudioPlayerState == AudioPlayerState.Stopped)
                return;

            _viewModel._audioPlayerService.StopAudio();
            _viewModel.StopTimer();
            _viewModel.AudioPlayerState = AudioPlayerState.Stopped;

            _audioPlayerEventService.PublishStopAudio();
        }
    }
}
