using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class GoNextCommand : CommandBase
    {
        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioPlayerEventService _audioPlayerEventService;

        public GoNextCommand(
            AudioPlayerService audioPlayerService,
            AudioPlayerEventService audioPlayerEventService
        )
        {
            _audioPlayerService = audioPlayerService;
            _audioPlayerEventService = audioPlayerEventService;
        }

        public override void Execute(object parameter)
        {
            _audioPlayerService.StopAudio();
            _audioPlayerEventService.PublishRequestAudio();
        }
    }
}
