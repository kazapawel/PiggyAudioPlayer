using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class GoPreviousCommand : CommandBase
    {
        private readonly AudioPlayerService _audioPlayerService;
        private readonly TimerService _timerService;

        //private readonly AudioPlayerEventService _audioPlayerEventService;

        public GoPreviousCommand(
            AudioPlayerService audioPlayerService,
            TimerService timerService
            //AudioPlayerEventService audioPlayerEventService
        )
        {
            _audioPlayerService = audioPlayerService;
            _timerService = timerService;
            //_audioPlayerEventService = audioPlayerEventService;
        }

        public override void Execute(object parameter)
        {
            _audioPlayerService.StopAudio();
            _timerService.StopTimer();
            //_audioPlayerEventService.PublishRequestAudio();
        }
    }
}
