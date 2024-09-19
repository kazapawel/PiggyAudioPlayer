using PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class AudioPlayerViewModel : ViewModelBase
    {
        #region Private Fields

        private readonly AudioPlayerService _audioPlayerService;
        private readonly TimerService _timerService;
        private readonly PlaylistService _playlistService;
        private readonly AudioPlayerExtendedEventService _eventService;
        private readonly LoadedTrackStore _loadedTrackStore;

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
                OnPropertyChanged(nameof(TimeCurrent));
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
            PlaylistService playlistService,
            AudioPlayerExtendedEventService eventService,
            LoadedTrackStore loadedTrackStore
        )
        {
            _audioPlayerService = audioPlayerService;
            _playlistService = playlistService;
            _eventService = eventService;
            _loadedTrackStore = loadedTrackStore;

            _timerService = new TimerService(this);

            PlayPauseAudioCommand = new PlayPauseAudioCommand(_audioPlayerService, _playlistService);
            StopAudioCommand = new StopAudioCommand(_audioPlayerService);
            GoNextCommad = new GoNextCommand(this, _audioPlayerService, _eventService);
            GoPreviousCommad = new GoPreviousCommand(_audioPlayerService, _timerService);

            _audioPlayerService.AudioPlaybackStarted += OnAudioPlaybackStarted;
            _audioPlayerService.AudioPlaybackPaused += OnAudioPlaybackPaused;
            _audioPlayerService.AudioPlaybackStopped += OnAudioPlaybackStopped;
            _audioPlayerService.AudioPlaybackEnded += OnAudioPlaybackEnded;

            //_playlistService.LoadTrackEvent += OnTrackLoaded;

            _loadedTrackStore.LoadedTrackChanged += OnLoadedTrackChanged;
        }

        private void OnLoadedTrackChanged()
        {
            MessageBox.Show("AudioPlayerViewModel: OnLoadedTrackChanged");

            if (string.IsNullOrWhiteSpace(_loadedTrackStore.CurrentTrack?.Path)) return;

            _audioPlayerService.PlayAudio(_loadedTrackStore.CurrentTrack.Path);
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
        ///     When audio ends tries to get next track and play it.
        /// </summary>
        private void OnAudioPlaybackEnded()
        {
            _timerService.StopTimer();

            var nextTrack = ShuffleOn
                ? _playlistService.GetRandomTrack()
                : _playlistService.GetNextTrack();

            _audioPlayerService.PlayAudio(nextTrack.Path); // to do: handle null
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

            _loadedTrackStore.LoadedTrackChanged -= OnLoadedTrackChanged;

            base.Dispose();
        }
    }
}
