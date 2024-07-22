using AudioPlayerEngine;
using PiggyAudioPlayer.Desktop.Wpf.Commands;
using System.Windows.Input;
using System.Windows.Threading;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    /// <summary>
    /// Temporary solution for state.
    /// </summary>
    public enum AudioPlayerState
    {
        Stopped = 0,
        Playing = 1,
        Paused = 2,
    }

    // this will probably change to main viewmodel
    public class AudioPlayerViewModel : ViewModelBase
    {
        #region Private Fields

        private PlaylistItemViewModel _loadedTrack;
        internal readonly AudioPlayerService _audioPlayerService;
        private AudioPlayerState _audioPlayerState;
        private readonly DispatcherTimer _timer;

        #endregion
        #region AudioPlayerService

        /// <summary>
        /// Current track path.
        /// </summary>
        //public string AudioPath { get; set; } = "C:/Do De Te.mp3";

        /// <summary>
        /// Current time of loaded audio content.
        /// </summary>
        public string TimeCurrent => _audioPlayerService.GetAudioCurrentTime().ToString(@"h\:mm\:ss");

        /// <summary>
        /// Total time of loaded audio content.
        /// </summary>
        public string TimeTotal => _audioPlayerService.GetAudioTotalTime().ToString(@"h\:mm\:ss");

        /// <summary>
        /// Audio position relative to audio's length. Represented as "percentage".
        /// </summary>
        public double Position
        {
            get => _audioPlayerService.GetAudioPosition();
            set
            {
                _audioPlayerService.SetAudioPosition(value);
                OnPropertyChanged(nameof(Position));
                OnPropertyChanged(nameof(TimeCurrent));
            }
        }

        /// <summary>
        /// Audio's volume.
        /// </summary>
        public double Volume
        {
            set => _audioPlayerService.SetAudioVolume(value);
        }

        #endregion
        #region AudioPlayerStateAndMode

        /// <summary>
        /// Temporary solution for state.
        /// </summary>
        public AudioPlayerState AudioPlayerState 
        {
            get => _audioPlayerState;
            set
            {
                if (_audioPlayerState != value)
                {
                    _audioPlayerState = value;
                    OnPropertyChanged(nameof(AudioPlayerState));
                }
            }
        }

        /// <summary>
        /// Flag that indicates loop state.
        /// </summary>
        public bool LoopOn { get; set; }

        /// <summary>
        /// Flag that indicates random play state.
        /// </summary>
        public bool ShuffleOn { get; set; }

        #endregion

        /// <summary>
        /// Current playlist.
        /// </summary>
        public PlaylistViewModel PlaylistViewModel { get; set; } = new PlaylistViewModel();

        /// <summary>
        /// Currently loaded audio.
        /// </summary>
        public PlaylistItemViewModel LoadedTrack
        {
            get => _loadedTrack;
            set
            {
                if (_loadedTrack != value)
                {
                    _loadedTrack = value;
                    OnPropertyChanged(nameof(LoadedTrack));
                }
            }
        }
        #region Commands

        public ICommand PlayPauseAudioCommand => new PlayPauseAudioCommand(this);
        public ICommand StopAudioCommand => new StopAudioCommand(this);
        public ICommand PlayNextTrackCommand => new PlayNextTrackCommand(this);
        public ICommand PlayPreviousTrackCommand => new PlayPreviousTrackCommand(this);

        #endregion

        /// <summary>
        /// Default constructor.
        /// </summary>
        public AudioPlayerViewModel()
        {
            // timer service
            _timer = new DispatcherTimer();
            _timer.Tick += new EventHandler(TimerTick);
            _timer.Interval = new TimeSpan(0, 0, 1);

            // audio player service
            _audioPlayerService = new AudioPlayerService();
            _audioPlayerService.AudioHasEndedEvent += OnAudioHasEnded;

            // delete this
            LoadedTrack = new PlaylistItemViewModel { Path = "C:/Do De Te.mp3" };
        }

        #region TIMER METHODS

        internal void StartTimer()
        {
            _timer.Start();

            // updates total time on startup
            OnPropertyChanged(nameof(TimeTotal));

            // updates current time on startup - shows 00:00;
            OnPropertyChanged(nameof(TimeCurrent));
            
            // updates audio position
            OnPropertyChanged(nameof(Position));
        }

        internal void StopTimer()
        {
            _timer?.Stop();

            // updates current time
            OnPropertyChanged(nameof(TimeCurrent));

            // updates total time
            OnPropertyChanged(nameof(TimeTotal));

            // updates audio position
            OnPropertyChanged(nameof(Position));
        }

        internal void TimerTick(object? sender, EventArgs e)
        {
            // updates current time
            OnPropertyChanged(nameof(TimeCurrent));

            // updates position
            OnPropertyChanged(nameof(Position));
        }

        #endregion

        /// <summary>
        /// Requests and plays next/random track
        /// </summary>
        private void OnAudioHasEnded(object sender, EventArgs eventArgs)
        {
            AudioPlayerState = AudioPlayerState.Stopped;

            LoadedTrack = ShuffleOn
                ? PlaylistViewModel.GoRandomTrack()
                : PlaylistViewModel.GoNextTrack();

            _audioPlayerService.PlayAudio(LoadedTrack.Path);
            StartTimer();
            AudioPlayerState = AudioPlayerState.Playing;
        }
    }
}
