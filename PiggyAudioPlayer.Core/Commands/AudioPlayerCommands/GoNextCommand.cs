using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Services;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class GoNextCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;
        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioPlayerExtendedEventService _eventService;

        public GoNextCommand(
            AudioPlayerViewModel viewModel,
            AudioPlayerService audioPlayerService,
            AudioPlayerExtendedEventService eventService
        )
        {
            _viewModel = viewModel;
            _audioPlayerService = audioPlayerService;
            _eventService = eventService;
        }

        public override void Execute(object parameter)
        {
            if (!_audioPlayerService.IsStopped)
                _audioPlayerService.StopAudio();

            if (_viewModel.ShuffleOn)
                _eventService.RequestRandomTrackEventPublish();
            else
                _eventService.RequestNextTrackEventPublish();
        }
    }
}
