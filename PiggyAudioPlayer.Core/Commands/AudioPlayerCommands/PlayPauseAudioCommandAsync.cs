using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class PlayPauseAudioCommandAsync : CommandBaseAsync
    {
        private readonly AudioPlayerViewModel _viewModel;
        private readonly IAudioPlayerService _audioPlayerService;
        private readonly AudioProviderStore _audioProvider;
        private readonly AudioPlayerEventService _eventService;

        public PlayPauseAudioCommandAsync(
            AudioPlayerViewModel viewModel,
            IAudioPlayerService audioPlayerService,
            AudioProviderStore audioProvider,
            AudioPlayerEventService eventService
        )
        {
            _viewModel = viewModel;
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
                switch (_viewModel.AudioPlayerState)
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

            _viewModel.AudioPlayerState = AudioPlayerState.Playing;
            //_viewModel.Lenght

            _audioPlayerService.Initialize(); // TO DO: async
            _audioPlayerService.PlayAudio(_audioProvider.LoadedAudioPath, _viewModel.Volume);

            _eventService.PublishAudioPlaybackStarted();
        }

        private void PauseAudio()
        {
            _viewModel.AudioPlayerState = AudioPlayerState.Paused;
            _audioPlayerService.PauseAudio();

            _eventService.PublishAudioPlaybackPaused();
        }

        private void ResumeAudio()
        {
            _viewModel.AudioPlayerState = AudioPlayerState.Playing;
            _audioPlayerService.ResumeAudio();

            _eventService.PublishAudioPlaybackStarted();
        }
    }
}
