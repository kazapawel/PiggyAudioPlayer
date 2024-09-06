using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.Stores;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands
{
    public class PlayPauseAudioCommand : CommandBase
    {
        private readonly AudioPlayerService _audioPlayerService;
        private readonly PlaylistStore _playlistStore;
        private readonly TimerService _timerService;

        public PlayPauseAudioCommand(
            AudioPlayerService audioPlayerService,
            PlaylistStore playlistStore,
            TimerService timerService
        )
        {
            _audioPlayerService = audioPlayerService;
            _timerService = timerService;
            _playlistStore = playlistStore;
        }

        public override void Execute(object parameter)
        {
            try
            {
                // play if stopped
                if (_audioPlayerService.IsStopped)
                {
                    var currentTrack = _playlistStore.GetCurrentTrack();
                    if (string.IsNullOrWhiteSpace(currentTrack.Path))
                    {
                        return;
                    }

                    _audioPlayerService.PlayAudio(currentTrack.Path); // throws if no path is set
                    _timerService.StartTimer();
                }

                // pause audio
                else if (_audioPlayerService.IsPlaying)
                {
                    _audioPlayerService.PauseAudio();
                    _timerService.StopTimer();
                }

                // resume paused
                else if (_audioPlayerService.IsPaused)
                {
                    _audioPlayerService.ResumeAudio();
                    _timerService.StartTimer();
                }
            }
            catch
            {
                // TO DO: implement something
                throw;
            };
        }
    }
}
