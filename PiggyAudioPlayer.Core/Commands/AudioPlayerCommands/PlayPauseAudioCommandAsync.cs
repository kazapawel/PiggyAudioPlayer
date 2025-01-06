using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels.Services;
using PiggyAudioPlayer.Core.ViewModels.Stores;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class PlayPauseAudioCommandAsync : CommandBaseAsync
    {
        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioProviderStore _audioProvider;
        private readonly AudioPlayerExtendedEventService _eventService;

        public PlayPauseAudioCommandAsync(
            AudioPlayerService audioPlayerService,
            AudioProviderStore audioProvider,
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
