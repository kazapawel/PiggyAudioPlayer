using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.Commands.Interfaces;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using PiggyAudioPlayer.Core.ViewModels.Services;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class StopAudioCommand : CommandBase
    {
        private readonly IAudioPlaybackState _audioPlaybackState;
        private readonly IAudioPlayerService _audioPlayerService;
        private readonly AudioPlayerEventService _eventService;

        public StopAudioCommand(
            IAudioPlaybackState audioPlaybackState,
            IAudioPlayerService audioPlayerService,
            AudioPlayerEventService eventService
        )
        {
            _audioPlaybackState = audioPlaybackState;
            _audioPlayerService = audioPlayerService;
            _eventService = eventService;
        }

        public override void Execute(object parameter = null)
        {
            if (_audioPlaybackState.AudioPlayerState == AudioPlayerState.Stopped)
                return;

            _eventService.PublishAudioPlaybackStoppedPreview();

            _audioPlayerService.StopAudio();
            _audioPlaybackState.AudioPlayerState = AudioPlayerState.Stopped;
            
            _eventService.PublishAudioPlaybackStopped();
        }
    }
}
