using PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class AudioPlayerViewModel : ViewModelBase
    {
        #region Private Fields

        private readonly AudioPlayerService _audioPlayerService;
        private readonly AudioPlayerExtendedEventService _eventService;
        private readonly AudioProviderStore _audioProvider;
        private readonly TimerService _timerService;

        #endregion
        #region Properties

        /// <summary>
        ///     Flag indicating that audio playback is playing or paused.
        /// </summary>
        public bool IsNotStopped => !_audioPlayerService.IsStopped;

        /// <summary>
        ///     Current time of loaded audio content.
        /// </summary>
        public string TimeCurrent => _audioPlayerService.GetAudioCurrentTime().ToString(@"h\:mm\:ss");

        /// <summary>
        ///     Total time of loaded audio content.
        /// </summary>
        public string TimeTotal => _audioPlayerService.GetAudioTotalTime().ToString(@"h\:mm\:ss");

        /// <summary>
        ///     Audio position relative to audio's length. Represented as "percentage".
        /// </summary>
        public double Position
        {
            get => _audioPlayerService.GetAudioPosition();
            set
            {
                _audioPlayerService.SetAudioPosition(value);
                NotifyPropertyChanged(nameof(TimeCurrent));
            }
        }

        /// <summary>
        ///     Audio's volume.
        /// </summary>
        public double Volume
        {
            set => _audioPlayerService.SetAudioVolume(value);
        }

        /// <summary>
        ///     Flag that indicates loop state.
        /// </summary>
        public bool LoopOn { get; set; }

        /// <summary>
        ///     Flag that indicates random play state.
        /// </summary>
        public bool ShuffleOn { get; set; }

        #endregion
        #region Commands

        public ICommand PlayPauseAudioCommand { get; set; }
        public ICommand StopAudioCommand { get; set; }
        public ICommand GoNextCommad { get; set; }
        public ICommand GoPreviousCommad { get; set; }

        #endregion

        /// <summary>
        ///     Default constructor.
        /// </summary>
        public AudioPlayerViewModel(
            AudioPlayerService audioPlayerService,
            AudioProviderStore audioProvider,
            AudioPlayerExtendedEventService eventService
        )
        {
            _audioPlayerService = audioPlayerService;
            _audioProvider = audioProvider;
            _eventService = eventService;

            _timerService = new TimerService(this);

            PlayPauseAudioCommand = new PlayAsyncCommand(_audioPlayerService, _audioProvider, _eventService);
            //PlayPauseAudioCommand = new PlayPauseAudioCommand(_audioPlayerService, _audioProvider, _eventService);
            StopAudioCommand = new StopAudioCommand(_audioPlayerService);
            GoNextCommad = new GoNextCommand(this, _audioPlayerService, _eventService);
            GoPreviousCommad = new GoPreviousCommand(this, _audioPlayerService, _eventService);

            _audioPlayerService.AudioPlaybackStarted += OnAudioPlaybackStarted;
            _audioPlayerService.AudioPlaybackPaused += OnAudioPlaybackPaused;
            _audioPlayerService.AudioPlaybackStopped += OnAudioPlaybackStopped;
            _audioPlayerService.AudioPlaybackEnded += OnAudioPlaybackEnded;

            _audioProvider.LoadedTrackChanged += OnLoadedTrackChanged;
        }

        private void OnLoadedTrackChanged()
        {
            //if (IsNotStopped)
            //    _audioPlayerService.StopAudio();

            //if (string.IsNullOrWhiteSpace(_audioProvider.LoadedAudioPath))
            //    return;

            //_audioPlayerService.PlayAudio(_audioProvider.LoadedAudioPath);

            OnLoadedAsync().Await();
        }

        private async Task OnLoadedAsync()
        {
            if (IsNotStopped)
                _audioPlayerService.StopAudio();

            if (string.IsNullOrWhiteSpace(_audioProvider.LoadedAudioPath))
                return;

            await _audioPlayerService.PlayAudioAsync(_audioProvider.LoadedAudioPath);
        }

        private void OnAudioPlaybackStarted()
        {
            _timerService.StartTimer();
        }

        private void OnAudioPlaybackPaused()
        {
            _timerService.StopTimer(); // test if not stopping timer is actually better
        }

        private void OnAudioPlaybackStopped()
        {
            _timerService.StopTimer();
        }

        /// <summary>
        ///     When audio ends requests another track.
        /// </summary>
        private void OnAudioPlaybackEnded()
        {
            _timerService.StopTimer();

            if (ShuffleOn)
                _eventService.RequestRandomTrackEventPublish();
            else
                _eventService.RequestNextTrackEventPublish();
        }

        /// <summary>
        ///     Clean up.
        /// </summary>
        public override void Dispose()
        {
            _audioPlayerService.AudioPlaybackStarted -= OnAudioPlaybackStarted;
            _audioPlayerService.AudioPlaybackPaused -= OnAudioPlaybackPaused;
            _audioPlayerService.AudioPlaybackStopped -= OnAudioPlaybackStopped;
            _audioPlayerService.AudioPlaybackEnded -= OnAudioPlaybackEnded;

            _audioProvider.LoadedTrackChanged -= OnLoadedTrackChanged;

            base.Dispose();
        }
    }

    public static class TaskExtensions
    {
        /// <summary>
        ///     This is used instead of async void.
        /// </summary>
        public async static void Await(this Task task)
        {
            await task;
        }
    }
}
