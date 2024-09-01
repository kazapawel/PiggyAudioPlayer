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

        private readonly AudioPlayerService _audioPlayerService;
        private readonly TimerService _timerService;
        private readonly LoadedAudioStore _loadedAudioStore;

        //private readonly AudioPlayerService audioPlayerService;

        //private bool _isStopped;
        #endregion
        #region Properties

        /// <summary>
        ///     Audio player's current state.
        /// </summary>
        public bool IsStopped => _audioPlayerService.IsStopped;
        //{
        //    get => 
        //    set
        //    {
        //        if (_isStopped != value)
        //        {
        //            _isStopped = value;
        //            OnPropertyChanged(nameof(IsStopped));
        //        }
        //    }
        //}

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
            AudioPlayerService audioPlayerService,
            TimerService timerService,
            LoadedAudioStore loadedAudioStore
        )
        {
            _audioPlayerService = audioPlayerService;
            _timerService = new TimerService(this);
            _loadedAudioStore = loadedAudioStore;

            PlayPauseAudioCommand = new PlayPauseAudioCommand(
                _audioPlayerService,
                _timerService,
                _loadedAudioStore
            );

            StopAudioCommand = new StopAudioCommand(
                _audioPlayerService,
                _timerService
            );

            GoNextCommad = new GoNextCommand(
                _audioPlayerService, 
                _timerService
            );

            GoPreviousCommad = new GoPreviousCommand(
                _audioPlayerService,
                _timerService
            );

            _audioPlayerService.AudioStopped += OnAudioStopped;
        }

        private void OnAudioStopped()
        {
            OnPropertyChanged(nameof(IsStopped));
        }

        public override void Dispose()
        {
            _audioPlayerService.AudioStopped -= OnAudioStopped;

            base.Dispose();
        }
    }
}
