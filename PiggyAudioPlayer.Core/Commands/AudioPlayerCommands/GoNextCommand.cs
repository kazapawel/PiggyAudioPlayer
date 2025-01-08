using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using PiggyAudioPlayer.Core.ViewModels.Services;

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
            if (_viewModel.AudioPlayerState != AudioPlayerState.Stopped)
                _audioPlayerService.StopAudio();

            if (_viewModel.ShuffleOn)
                _eventService.PublishRequestRandomTrackEvent();
            else
                _eventService.PublishRequestNextTrackEvent();
        }
    }
}
