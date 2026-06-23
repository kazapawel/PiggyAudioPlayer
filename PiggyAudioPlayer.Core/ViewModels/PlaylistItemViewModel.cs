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
        private bool isPlaying;

        #endregion
        #region PUBLIC PROPERTIES

        public string Title => _model.Metadata is null ? (_model.FileName ?? _model.Path) : (_model.Metadata.Title ?? "-");
        public string Artist => _model.Metadata is null ? (_model.FileName ?? _model.Path) : _model.Metadata.Artist;
        public bool IsCorrupted { get; init; }
        public string Album => _model?.Metadata?.Album ?? string.Empty;
        public string Path => _model.Path;
        public string TimeTotal => $"{_model.Metadata?.Duration.Hours * 60 + _model.Metadata?.Duration.Minutes}:{_model.Metadata?.Duration.Seconds:D2}";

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

        public PlaylistItemViewModel(AudioFile model)
        {
            _model = model;
        }

        public PlaylistItemViewModel(
            AudioFile model,
            string error = default
        )
        {
            _model = model;
            IsCorrupted = true;
        }
    }
}
