using AudioPlayerEngine;
using PiggyAudioPlayer.Desktop.Wpf.Commands;
using PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using System.Configuration;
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

        internal readonly AudioPlayerService _audioPlayerService;
        private readonly LoadedAudioStore _loadedAudioStore;
        private AudioPlayerState _audioPlayerState;
        private readonly DispatcherTimer _timer;

        internal string audioPath;

        #endregion
        #region Properties

        /// <summary>
        ///     Audio player's current state.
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
                OnPropertyChanged(nameof(Position));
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

        #endregion
        #region Commands

        public ICommand PlayPauseAudioCommand => new PlayPauseAudioCommand(this);
        public ICommand StopAudioCommand => new StopAudioCommand(this);

        #endregion

        /// <summary>
        ///     Default constructor.
        /// </summary>
        public AudioPlayerViewModel(
            AudioPlayerService audioPlayerService,
            LoadedAudioStore loadedAudioStore
        )
        {
            // timer service
            _timer = new DispatcherTimer();
            _timer.Tick += new EventHandler(TimerTick);
            _timer.Interval = new TimeSpan(0, 0, 1);

            _audioPlayerService = audioPlayerService;
            _audioPlayerService.AudioHasEndedEvent += OnAudioHasEnded;

            _loadedAudioStore = loadedAudioStore;
            _loadedAudioStore.AudioLoaded += OnAudioLoaded;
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
        ///     Plays next track.
        /// </summary>
        private void OnAudioHasEnded(object sender, EventArgs eventArgs)
        {
            StopTimer();
            AudioPlayerState = AudioPlayerState.Stopped;

            //LoadedTrack = ShuffleOn
            //    ? PlaylistViewModel.GoRandomTrack()
            //    : PlaylistViewModel.GoNextTrack();

            //_audioPlayerService.PlayAudio(LoadedTrack.Path);
            StartTimer();
            AudioPlayerState = AudioPlayerState.Playing;
        }

        /// <summary>
        /// 
        /// </summary>
        private void OnAudioLoaded(string path)
        {
            // stop if audio is playing or paused
            if (AudioPlayerState != AudioPlayerState.Stopped)
            {
                _audioPlayerService.StopAudio();
                StopTimer();
                AudioPlayerState = AudioPlayerState.Stopped;
            }

            // play loeaded audio
            audioPath = path;
            _audioPlayerService.PlayAudio(audioPath);
            StartTimer();
            AudioPlayerState = AudioPlayerState.Playing;
        }

        public override void Dispose()
        {
            _loadedAudioStore.AudioLoaded -= OnAudioLoaded;
            base.Dispose();
        }
    }
}
