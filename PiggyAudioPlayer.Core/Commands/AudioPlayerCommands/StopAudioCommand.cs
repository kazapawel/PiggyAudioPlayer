using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels.Services;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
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
