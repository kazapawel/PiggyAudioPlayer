using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class PlayPauseAudioCommand : CommandBase
    {
        private readonly AudioPlayerService _audioPlayerService;
        private readonly PlaylistService _playlistService;

        public PlayPauseAudioCommand(
            AudioPlayerService audioPlayerService,
            PlaylistService playlistService
        )
        {
            _audioPlayerService = audioPlayerService;
            _playlistService = playlistService;
        }

        public override void Execute(object parameter)
        {
            try
            {
                // play if stopped
                if (_audioPlayerService.IsStopped)
                {
                    var currentTrack = _playlistService.GetCurrentTrack();
                    if (string.IsNullOrWhiteSpace(currentTrack.Path)) return;

                    _audioPlayerService.PlayAudio(currentTrack.Path); // throws if no path is set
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
