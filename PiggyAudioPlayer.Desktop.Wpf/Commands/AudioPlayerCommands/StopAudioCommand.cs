using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class StopAudioCommand : CommandBase
    {
        private readonly AudioPlayerService _audioPlayerService;
        private readonly TimerService _timerService;

        public StopAudioCommand(AudioPlayerService audioPlayerService, TimerService timerService)
        {
            _audioPlayerService = audioPlayerService;
            _timerService = timerService;
        }

        public override void Execute(object parameter)
        {
            if (_audioPlayerService.IsStopped) return;
            _audioPlayerService.StopAudio();
            //_timerService.StopTimer();
        }
    }
}
