using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class PlayPauseAudioCommandAsync : CommandBaseAsync
    {
        private readonly AudioPlayerViewModel _audioPlayerViewModel;
        private readonly IAudioPlayerService _audioPlayerService;
        private readonly AudioProviderStore _audioProvider;
        private readonly AudioPlayerEventService _eventService;

        public PlayPauseAudioCommandAsync(
            AudioPlayerViewModel audioPlayerViewModel,
            IAudioPlayerService audioPlayerService,
            AudioProviderStore audioProvider,
            AudioPlayerEventService eventService
        )
        {
            _audioPlayerViewModel = audioPlayerViewModel;
            _audioPlayerService = audioPlayerService;
            _audioProvider = audioProvider;
            _eventService = eventService;
        }

        protected override async Task ExecuteAsync(object parameter)
        {
            if (string.IsNullOrWhiteSpace(_audioProvider.LoadedAudioPath))
            {
                _eventService.PublishRequestFirstTrackEvent();
                return;
            }

            try
            {
                switch (_audioPlayerViewModel.AudioPlayerState)
                {
                    case AudioPlayerState.Stopped:
                        await PlayAudioAsync();
                        break;
                    case AudioPlayerState.Playing:
                        PauseAudio();
                        break;
                    case AudioPlayerState.Paused:
                        ResumeAudio();
                        break;
                }
            }
            catch (Exception)
            {
                // TO DO: error service
                throw;
            };
        }

        private async Task PlayAudioAsync()
        {
            _eventService.PublishAudioPlaybackStartedPreview();

            _audioPlayerViewModel.AudioPlayerState = AudioPlayerState.Playing;

            await _audioPlayerService.LoadAudioAsync(_audioProvider.LoadedAudioPath);
            _audioPlayerService.PlayAudio();

            _eventService.PublishAudioPlaybackStarted();
        }

        private void PauseAudio()
        {
            _audioPlayerViewModel.AudioPlayerState = AudioPlayerState.Paused;
            _audioPlayerService.PauseAudio();

            _eventService.PublishAudioPlaybackPaused();
        }

        private void ResumeAudio()
        {
            _audioPlayerViewModel.AudioPlayerState = AudioPlayerState.Playing;
            _audioPlayerService.ResumeAudio();

            _eventService.PublishAudioPlaybackStarted();
        }
    }
}
