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
            LoadedAudioStore loadedAudioStore
        )
        {
            _audioPlayerService = audioPlayerService;
            _loadedAudioStore = loadedAudioStore;
            _timerService = new TimerService(this);

            PlayPauseAudioCommand = new PlayPauseAudioCommand(
                _audioPlayerService,
                _loadedAudioStore,
                _timerService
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

            //_audioPlayerService.AudioPlaybackStarted += OnAudioPlaybackChanged;
            //_audioPlayerService.AudioPlaybackStopped += OnAudioPlaybackChanged;
            _audioPlayerService.AudioPlaybackEnded += OnAudioPlaybackEnded;
        }

        private void OnAudioPlaybackEnded()
        {
            OnPropertyChanged(nameof(IsNotStopped));

            var nextTrack = _trackProvider.GetNextTrack();
            _audioPlayerService.PlayAudio(nextTrack);
            
            OnPropertyChanged(nameof(IsNotStopped));
        }

        public override void Dispose()
        {
            _audioPlayerService.AudioPlaybackStarted -= OnAudioPlaybackEnded;

            base.Dispose();
        }
    }
}
