using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.Services;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class PlayAudioAsyncCommand : CommandBaseAsync
    {
        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioProviderService _audioProvider;
        private readonly AudioPlayerExtendedEventService _eventService;

        public PlayAudioAsyncCommand(
            AudioPlayerService audioPlayerService,
            AudioProviderService audioProvider,
            AudioPlayerExtendedEventService eventService
        )
        {
            _audioPlayerService = audioPlayerService;
            _audioProvider = audioProvider;
            _eventService = eventService;
        }
        protected override async Task ExecuteAsync(object parameter)
        {
            try
            {
                // play if stopped
                if (_audioPlayerService.IsStopped)
                {
                    if (string.IsNullOrWhiteSpace(_audioProvider.LoadedAudioPath))
                        _eventService.RequestFirstTrackEventPublish();
                    else
                        await _audioPlayerService.PlayAudioAsync(_audioProvider.LoadedAudioPath);
                }

                // pause audio
                else if (_audioPlayerService.IsPlaying)
                    _audioPlayerService.PauseAudio();

                // resume paused
                else if (_audioPlayerService.IsPaused)
                    _audioPlayerService.ResumeAudio();
            }
            catch (Exception)
            {
                // TO DO: error service
                throw;
            };
        }
    }
}
