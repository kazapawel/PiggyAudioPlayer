using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class PlayPauseAudioCommandAsync : CommandBaseAsync
    {
        private readonly IAudioPlaybackState _audioPlaybackState;
        private readonly IAudioPlayerService _audioPlayerService;
        private readonly AudioFileStore _audioFileStore;
        private readonly AudioPlayerEventService _eventService;

        public PlayPauseAudioCommandAsync(
            IAudioPlaybackState audioPlaybackState,
            IAudioPlayerService audioPlayerService,
            AudioFileStore audioFileStore,
            AudioPlayerEventService eventService
        )
        {
            _audioPlaybackState = audioPlaybackState;
            _audioPlayerService = audioPlayerService;
            _audioFileStore = audioFileStore;
            _eventService = eventService;
        }

        public override async Task ExecuteAsync(object parameter = default)
        {
            if (_audioFileStore.AudioFile == default)
            {
                _eventService.PublishRequestFirstTrackEvent();
                return;
            }

            try
            {
                switch (_audioPlaybackState.AudioPlayerState)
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
                // TO DO: log error
                return;
            }
        }

        private async Task PlayAudioAsync()
        {
            _eventService.PublishAudioPlaybackStartedPreview();

            var initResult = await _audioPlayerService.LoadAudioAsync(_audioFileStore.AudioFile.Path);

            if (!initResult)
            {
                _eventService.PublishAudioPlaybackStoppedPreview(); // temporary solution for removing is playing flag
                return;
            }

            _audioPlaybackState.AudioPlayerState = AudioPlayerState.Playing;
            _audioPlayerService.PlayAudio();
            _eventService.PublishAudioPlaybackStarted();
        }

        private void PauseAudio()
        {
            _audioPlaybackState.AudioPlayerState = AudioPlayerState.Paused;
            _audioPlayerService.PauseAudio();

            _eventService.PublishAudioPlaybackPaused();
        }

        private void ResumeAudio()
        {
            _audioPlaybackState.AudioPlayerState = AudioPlayerState.Playing;
            _audioPlayerService.ResumeAudio();

            _eventService.PublishAudioPlaybackStarted();
        }
    }
}
