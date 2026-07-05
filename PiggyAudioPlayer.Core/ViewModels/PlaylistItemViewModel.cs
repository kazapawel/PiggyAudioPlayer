using PiggyAudioPlayer.Core.Models;
using PiggyAudioPlayer.Core.ViewModels.Base;

namespace PiggyAudioPlayer.Core.ViewModels
{
    /// <summary>
    ///     View model class for audio file in playlist. 
    /// </summary>
    public class PlaylistItemViewModel : ViewModelBase
    {
        #region PRIVATE MEMBERS

        private readonly AudioFile _model;
        private readonly string? _errorMessage;
        private bool isPlaying;

        #endregion
        #region PUBLIC PROPERTIES

        public string Title => IsCorrupted
            ? _model.FileName ?? _model.Path
            : _model.Metadata is null 
                ? (_model.FileName ?? _model.Path) 
                : (_model.Metadata.Title ?? _model.FileName ?? _model.Path);
        
        /// <summary>
        ///     I heard you like riddles.
        /// </summary>
        public string Artist => IsCorrupted
            ? _errorMessage ?? "Unknown error"
            : _model.Metadata is null 
                ? (_model.FileName ?? _model.Path)
                : (string.IsNullOrWhiteSpace(_model.Metadata.Artist) 
                    ? _model.FileName ?? _model.Path
                    : $"{_model.Metadata.Artist}{(_model.Metadata.Album != null ? $" - {_model.Metadata.Album}" : "")}" ?? _model.FileName ?? "-");

        public string Path => _model.Path;
        public string TimeTotal => $"{_model.Metadata?.Duration.Hours * 60 + _model.Metadata?.Duration.Minutes}:{_model.Metadata?.Duration.Seconds:D2}";
        public bool IsCorrupted { get; }
        
        internal AudioFile GetModel() => _model;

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

        public PlaylistItemViewModel(
            AudioFile model,
            bool isCorrupted = false,
            string? errorMessage = default
        )
        {
            _model = model;
            IsCorrupted = isCorrupted;
            _errorMessage = errorMessage;
        }
    }
}
