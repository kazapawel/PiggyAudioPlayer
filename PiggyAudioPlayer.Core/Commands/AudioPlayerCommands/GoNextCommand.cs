using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class GoNextCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;
        private readonly AudioPlayerEventService _eventService;

        public GoNextCommand(
            AudioPlayerViewModel viewModel,
            AudioPlayerEventService eventService
        )
        {
            _viewModel = viewModel;
            _eventService = eventService;
        }

        public override void Execute(object parameter)
        {
            if (_viewModel.ShuffleOn)
                _eventService.PublishRequestRandomTrackEvent();
            else
                _eventService.PublishRequestNextTrackEvent();
        }
    }
}
