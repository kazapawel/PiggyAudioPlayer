using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using PiggyAudioPlayer.Core.ViewModels.Services;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class StopAudioCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;
        private readonly IAudioPlayerService _audioPlayerService;
        private readonly AudioPlayerEventService _eventService;

        public StopAudioCommand(
            AudioPlayerViewModel viewModel,
            IAudioPlayerService audioPlayerService,
            AudioPlayerEventService eventService
        )
        {
            _viewModel = viewModel;
            _audioPlayerService = audioPlayerService;
            _eventService = eventService;
        }

        public override void Execute(object parameter)
        {
            if (_viewModel.AudioPlayerState == AudioPlayerState.Stopped)
                return;

            _eventService.PublishAudioPlaybackStoppedPreview();

            _audioPlayerService.StopAudio();
            _viewModel.AudioPlayerState = AudioPlayerState.Stopped;
            //_viewModel.TimeTotal = 0;
            
            _eventService.PublishAudioPlaybackStopped();
        }
    }
}
