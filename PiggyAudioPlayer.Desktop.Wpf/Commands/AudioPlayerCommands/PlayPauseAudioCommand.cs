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

        //private readonly AudioPlayerEventService _audioPlayerEventService;

        public PlayPauseAudioCommand(
            AudioPlayerService audioPlayerService,
            PlaylistStore loadedAudioStore,
            TimerService timerService
            //AudioPlayerEventService audioPlayerEventService
        )
        {
            _audioPlayerService = audioPlayerService;
            _timerService = timerService;
            _playlistStore = loadedAudioStore;

            //_audioPlayerEventService = audioPlayerEventService;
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

                    //_audioPlayerEventService.PublishPlayAudio();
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
