using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class PlayPauseAudioCommand : CommandBase
    {
        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioProviderStore _audioProvider;

        public PlayPauseAudioCommand(
            AudioPlayerService audioPlayerService, 
            AudioProviderStore audioProvider
        )
        {
            _audioPlayerService = audioPlayerService;
            _audioProvider = audioProvider;
        }

        public override void Execute(object parameter)
        {
            try
            {
                // play if stopped
                if (_audioPlayerService.IsStopped)
                {
                    if (string.IsNullOrWhiteSpace(_audioProvider.LoadedAudioPath))
                        return;

                    _audioPlayerService.PlayAudio(_audioProvider.LoadedAudioPath); // throws if no path is set
                }

                // pause audio
                else if (_audioPlayerService.IsPlaying)
                    _audioPlayerService.PauseAudio();

                // resume paused
                else if (_audioPlayerService.IsPaused)
                    _audioPlayerService.ResumeAudio();
            }
            catch
            {
                // TO DO: implement errors display service
                throw;
            };
        }
    }
}
