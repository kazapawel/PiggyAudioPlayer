using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.AudioPlayerCommands;
using PiggyAudioPlayer.Core.Extensions;
using PiggyAudioPlayer.Core.ViewModels.Base;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using PiggyAudioPlayer.Core.ViewModels.Services;
using System.Windows.Input;


namespace PiggyAudioPlayer.Core.ViewModels
{
    /// <summary>
    ///     Enum representing audio playback state.
    /// </summary>
    public enum AudioPlayerState
    {
        Stopped = 0,
        Playing = 1,
        Paused = 2,
    }

    public class AudioPlayerViewModel : ViewModelBase, IAudioPlaybackState, IAudioVolume
    {
        #region PrivateFields

        private readonly IAudioPlayerService _audioPlayerService;
        private readonly IAudioPlayerSettingsProvider _audioPlayerSettingsProvider;

        private readonly AudioFileStore _audioFileStore;
        private readonly AudioPlayerEventService _eventService;

        private readonly AudioPlayerUpdateService _timerService;

        private AudioPlayerState _audioPlayerState;

        #endregion
        #region Properties

        /// <summary>
        ///     Audio playback state.
        /// </summary>
        public AudioPlayerState AudioPlayerState
        {
            get => _audioPlayerState;
            set
            {
                if (value == _audioPlayerState)
                    return;

                _audioPlayerState = value;
                NotifyPropertyChanged(nameof(AudioPlayerState));
                NotifyPropertyChanged(nameof(IsNotStopped));
            }
        }

        /// <summary>
        ///     Current time of loaded audio content.
        /// </summary>
        public string TimeCurrent => _audioPlayerService.CurrentTime?.ToString(@"h\:mm\:ss");

        /// <summary>
        ///     Total time of loaded audio content.
        /// </summary>
        public string TimeTotal => _audioPlayerService.TotalTime?.ToString(@"h\:mm\:ss");

        /// <summary>
        ///     Audio position relative to audio's length. Represented as "percentage".
        /// </summary>
        public double Position
        {
            get => _audioPlayerService.Position;
            set
            {
                _audioPlayerService.Position = value;
                NotifyPropertyChanged(nameof(TimeCurrent));
            }
        }

        /// <summary>
        ///     Audio's volume.
        /// </summary>
        public double Volume
        {
            get => _audioPlayerService.Volume;
            set
            {
                _audioPlayerService.Volume = value;
                NotifyPropertyChanged(nameof(Volume));
            }
        }

        /// <summary>
        ///     Flag that indicates loop state.
        /// </summary>
        public bool LoopOn { get; set; }

        /// <summary>
        ///     Flag that indicates random play state.
        /// </summary>
        public bool ShuffleOn { get; set; }

        /// <summary>
        ///     Flag indicating that audio playback is playing or paused.
        /// </summary>
        public bool IsNotStopped => _audioPlayerState != AudioPlayerState.Stopped;

        #endregion
        #region Commands

        public ICommand PlayPauseAudioCommand { get; set; }
        public ICommand StopAudioCommand { get; set; }
        public ICommand GoNextCommad { get; set; }
        public ICommand GoPreviousCommad { get; set; }
        public ICommand LoadUserSettingsCommand { get; set; }
        public ICommand SaveUserSettingsCommand { get; set; }

        #endregion

        /// <summary>
        ///     Default constructor.
        /// </summary>
        public AudioPlayerViewModel(
            IAudioPlayerService audioPlayerService,
            IAudioPlayerSettingsProvider audioPlayerSettingsProvider,
            AudioFileStore audioFileStore,
            AudioPlayerEventService eventService
        )
        {
            _audioPlayerService = audioPlayerService;
            _audioPlayerSettingsProvider = audioPlayerSettingsProvider;
            _audioFileStore = audioFileStore;
            _eventService = eventService;
            _timerService = new AudioPlayerUpdateService(this);

            PlayPauseAudioCommand = new PlayPauseAudioCommandAsync(this, _audioPlayerService, _audioFileStore, _eventService);
            StopAudioCommand = new StopAudioCommand(this, _audioPlayerService, _eventService);
            GoNextCommad = new GoNextCommand(this, _eventService);
            GoPreviousCommad = new GoPreviousCommand(this, _eventService);
            LoadUserSettingsCommand = new LoadUserSettingsCommand(this, _audioPlayerSettingsProvider);
            SaveUserSettingsCommand = new SaveUserSettingsCommand(this, _audioPlayerSettingsProvider);

            _eventService.AudioPlaybackStarted += OnAudioPlaybackStarted;
            _eventService.AudioPlaybackPaused += OnAudioPlaybackPaused;
            _eventService.AudioPlaybackStopped += OnAudioPlaybackStopped;
            _audioPlayerService.AudioEnded += OnAudioEnded;
            _audioFileStore.LoadedTrackChanged += OnLoadedTrackChanged;
        }

        private void OnLoadedTrackChanged()
        {
            OnLoadedAsync().Await();
        }

        private async Task OnLoadedAsync()
        {
            if (AudioPlayerState != AudioPlayerState.Stopped)
            {
                AudioPlayerState = AudioPlayerState.Stopped;
                _eventService.PublishAudioPlaybackStoppedPreview();

                _audioPlayerService.StopAudio();

                _eventService.PublishAudioPlaybackStopped();
            }

            if (_audioFileStore.AudioFile == default)
                return;

            _eventService.PublishAudioPlaybackStartedPreview();

            var initResult = await _audioPlayerService.LoadAudioAsync(_audioFileStore.AudioFile.Path);

            if (!initResult)
            {
                _eventService.PublishAudioPlaybackStoppedPreview(); // temporary solution for removing is playing flag
                return;
            }
            
            AudioPlayerState = AudioPlayerState.Playing;
            _audioPlayerService.PlayAudio();
            _eventService.PublishAudioPlaybackStarted();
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
        private void OnAudioEnded()
        {
            _timerService.StopTimer();

            if (ShuffleOn)
                _eventService.PublishRequestRandomTrackEvent();
            else
                _eventService.PublishRequestNextTrackEvent();
        }

        /// <summary>
        ///     Clean up.
        /// </summary>
        public override void Dispose()
        {
            _eventService.AudioPlaybackStarted -= OnAudioPlaybackStarted;
            _eventService.AudioPlaybackPaused -= OnAudioPlaybackPaused;
            _eventService.AudioPlaybackStopped -= OnAudioPlaybackStopped;
            _eventService.AudioPlaybackEnded -= OnAudioEnded;
            _audioFileStore.LoadedTrackChanged -= OnLoadedTrackChanged;

            base.Dispose();
        }
    }
}
