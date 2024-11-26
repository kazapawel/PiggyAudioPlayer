using PiggyAudioPlayer.Desktop.Wpf.Models.AudioFileMetadata;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    /// <summary>
    ///     View model class for audio file in playlist. 
    /// </summary>
    public class PlaylistItemViewModel : ViewModelBase
    {
        #region PRIVATE MEMBERS

        private AudioFileMetadata _model;
        private bool isPlaying;

        #endregion
        #region PUBLIC PROPERTIES

        public bool IsCorrupted => _model.IsCorrupted;
        public string Title => _model.IsCorrupted ? _model.FileName : _model.Title ?? _model.FileName;
        public string Artist => _model.Artist;//model.IsCorrupted ? model.ExceptionName : model.Artist ?? model.Path;
        public string Album => _model.Album ?? string.Empty;
        public string Path => _model.Path;
        public string TimeTotal => $"{_model.Duration.Hours * 60 + _model.Duration.Minutes}:{_model.Duration.Seconds:D2}";
        public string FileProperties => _model.AudioSampleRate.ToString();//model.IsCorrupted ? model.ErrorMessage : $"{model.Description} | {(model.AudioChannels > 1 ? "stereo" : "mono")} | {model.AudioSampleRate} Hz | {model.BitsPerSample}";

        /// <summary>
        ///     Flag for icon display.
        /// </summary>
        public bool IsPlaying
        {
            get => isPlaying;
            set
            {
                if (isPlaying != value)
                {
                    isPlaying = value;
                    NotifyPropertyChanged(nameof(IsPlaying));
                }
            }
        }

        #endregion

        /// <summary>
        ///     Default constructor.
        /// </summary>
        public PlaylistItemViewModel(AudioFileMetadata audioFileMetadata)
        {
            _model = audioFileMetadata;
        }
    }
}
