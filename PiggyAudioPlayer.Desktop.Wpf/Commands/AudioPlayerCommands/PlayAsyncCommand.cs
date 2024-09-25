using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class PlayAsyncCommand : CommandBaseAsync
    {
        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioProviderStore _audioProvider;
        private readonly AudioPlayerExtendedEventService _eventService;

        public PlayAsyncCommand(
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
                        await Task.Run(() => _audioPlayerService.PlayAudio(_audioProvider.LoadedAudioPath)); // throws if no path is set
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
