using AudioPlayerEngine;
using PiggyAudioPlayer.Desktop.Wpf.Commands;
using PiggyAudioPlayer.Desktop.Wpf.Commands.AudioPlayerCommands;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using System.Configuration;
using System.Windows.Input;
using System.Windows.Threading;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    public class AudioPlayerViewModel : ViewModelBase
    {
        #region Private Fields

        private readonly AudioPlaybackService _audioPlaybackService;
        private readonly TimerService _timerService;
        private readonly LoadedAudioStore _loadedAudioStore;

        //private readonly AudioPlayerService audioPlayerService;

        private bool _isStopped;
        #endregion
        #region Properties

        /// <summary>
        ///     Audio player's current state.
        /// </summary>
        public bool IsStopped
        {
            get => _isStopped;
            set
            {
                if (_isStopped != value)
                {
                    _isStopped = value;
                    OnPropertyChanged(nameof(IsStopped));
                }
            }
        }

        /// <summary>
        ///     Current time of loaded audio content.
        /// </summary>
        public string TimeCurrent
        {
            get => _audioPlayerService.GetAudioCurrentTime().ToString(@"h\:mm\:ss");
        }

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
            AudioPlaybackService audioPlaybackService,
            TimerService timerService,
            LoadedAudioStore loadedAudioStore
        )
        {
            _audioPlaybackService = audioPlaybackService;
            _timerService = new TimerService(this);
            _loadedAudioStore = loadedAudioStore;

            PlayPauseAudioCommand = new PlayPauseAudioCommand();
            StopAudioCommand = new StopAudioCommand();

            _audioPlayerEventService = audioPlayerEventService;
            
            // put in event handler for audio stopped event
            //_viewModel.IsStopped = AudioPlayerState.Stopped;

        }

        public override void Dispose()
        {
            base.Dispose();
        }
    }
}
