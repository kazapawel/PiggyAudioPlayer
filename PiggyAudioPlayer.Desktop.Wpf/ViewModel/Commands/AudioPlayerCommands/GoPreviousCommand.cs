using PiggyAudioPlayer.Desktop.Wpf.ViewModel.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.ViewModel.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModel.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModel.Commands.AudioPlayerCommands
{
    public class GoPreviousCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;
        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioPlayerExtendedEventService _eventService;

        public GoPreviousCommand(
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
                _eventService.RequestPreviousTrackEventPublish();
        }
    }
}
