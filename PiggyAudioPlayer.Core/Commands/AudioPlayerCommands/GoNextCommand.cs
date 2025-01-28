using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class GoNextCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;
        private readonly IAudioPlayerService _audioPlayerService;
        private readonly AudioPlayerEventService _eventService;

        public GoNextCommand(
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
            try
            {
                if (_viewModel.ShuffleOn)
                    _eventService.PublishRequestRandomTrackEvent();
                else
                    _eventService.PublishRequestNextTrackEvent();
            }
            catch (Exception e)
            {

                throw;
            }
            
        }
    }
}
