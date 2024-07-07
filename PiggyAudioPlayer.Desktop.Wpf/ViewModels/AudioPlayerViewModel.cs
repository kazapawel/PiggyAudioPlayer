using AudioPlayerEngine;
using PiggyAudioPlayer.Desktop.Wpf.Commands;
using System.Diagnostics;
using System.Windows;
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

    public class AudioPlayerViewModel : ViewModelBase
    {
        #region Private Fields

        private AudioPlayerState _audioPlayerState;
        private readonly DispatcherTimer _timer;

        #endregion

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
        /// Current time of loaded audio content.
        /// </summary>
        public string TimeCurrent
        {
            get
            {
                return AudioPlayerService.GetAudioCurrentTime().ToString(@"h\:mm\:ss");
                //var time = AudioPlayer.GetAudioCurrentTime();
                //return time != TimeSpan.Zero
                //    ? time.ToString(@"h\:mm\:ss")
                //    : "--:--";
            }
        }

        /// <summary>
        /// Total time of loaded audio content.
        /// </summary>
        public string TimeTotal
        {
            get
            {
                return AudioPlayerService.GetAudioTotalTime().ToString(@"h\:mm\:ss");
                //var time = AudioPlayer.GetAudioTotalTime();
                //return time != TimeSpan.Zero
                //    ? time.ToString(@"h\:mm\:ss")
                //    : "--:--";
            }
        }

        /// <summary>
        /// Audio position relative to audio's length. Represented as "percentage".
        /// </summary>
        public double Position
        {
            get => AudioPlayerService.GetAudioPosition();
            set
            {
                AudioPlayerService.SetAudioPosition(value);
                OnPropertyChanged(nameof(Position));
                OnPropertyChanged(nameof(TimeCurrent));
            }
        }

        public AudioPlayer AudioPlayerService { get; set; }
        public ICommand PlayPauseAudioCommand => new PlayPauseAudioCommand(this);
        public ICommand StopAudioCommand => new StopAudioCommand(this);

        /// <summary>
        /// Default constructor.
        /// </summary>
        public AudioPlayerViewModel()
        {
            _timer = new DispatcherTimer();
            _timer.Tick += new EventHandler(TimerTick);
            _timer.Interval = new TimeSpan(0, 0, 1);

            AudioPlayerService = new AudioPlayer();
            AudioPlayerService.AudioHasEndedEvent += OnAudioHasEnded;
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

        private void OnAudioHasEnded(object sender, EventArgs eventArgs)
        {
            AudioPlayerState = AudioPlayerState.Stopped;
        }
    }
}
