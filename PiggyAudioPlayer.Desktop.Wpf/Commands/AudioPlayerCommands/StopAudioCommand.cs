using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class StopAudioCommand : CommandBase
    {
        private readonly AudioPlayerService _audioPlayerService;

        public StopAudioCommand(AudioPlayerService audioPlayerService)
        {
            _audioPlayerService = audioPlayerService;
        }

        public override void Execute(object parameter)
        {
            if (_audioPlayerService.IsStopped) 
                return;
            
            _audioPlayerService.StopAudio();
        }
    }
}
