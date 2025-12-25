using PiggyAudioPlayer.Core.Models.AudioFileMetadata;
using PiggyAudioPlayer.Core.ViewModels.Base;

namespace PiggyAudioPlayer.Core.ViewModels
{
    /// <summary>
    ///     View model class for audio file in playlist. 
    /// </summary>
    public class PlaylistItemViewModel : ViewModelBase
    {
        #region PRIVATE MEMBERS

        private readonly AudioFileMetadata _model;
        private bool isPlaying;

        #endregion
        #region PUBLIC PROPERTIES

        public bool IsCorrupted => _model.IsCorrupted;
        public string Artist => _model.IsCorrupted ? _model.ErrorMessage : _model.Artist ?? _model.Path;
        public string Album => _model.Album ?? string.Empty;
        public string Path => _model.Path;
        public string TimeTotal => $"{_model.Duration.Hours * 60 + _model.Duration.Minutes}:{_model.Duration.Seconds:D2}";
        public string Title
        {
            get
            {
                if (_model.IsCorrupted)
                {
                    return _model.FileName
                        ?? _model.Title
                        ?? "-";
                }

                return _model.Title
                    ?? _model.FileName
                    ?? "-";
            }
        }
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
