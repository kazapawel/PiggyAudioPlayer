using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class PlayPauseAudioCommand : CommandBase
    {
        private readonly AudioPlayerService _audioPlayerService;
        private readonly LoadedTrackStore _loadedTrackStore;

        public PlayPauseAudioCommand(
            AudioPlayerService audioPlayerService,
            LoadedTrackStore loadedTrackStore
        )
        {
            _audioPlayerService = audioPlayerService;
            _loadedTrackStore = loadedTrackStore;
        }

        public override void Execute(object parameter)
        {
            try
            {
                // play if stopped
                if (_audioPlayerService.IsStopped)
                {
                    //var currentTrack = _playlistService.GetCurrentTrack();
                    //if (string.IsNullOrWhiteSpace(currentTrack.Path)) return;

                    if(string.IsNullOrWhiteSpace(_loadedTrackStore.LoadedAudioPath))
                    {
                        return;
                    }

                    _audioPlayerService.PlayAudio(_loadedTrackStore.LoadedAudioPath); // throws if no path is set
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
