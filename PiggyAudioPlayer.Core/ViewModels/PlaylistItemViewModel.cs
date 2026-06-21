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

        public string Title => _model.Metadata is null  ? _model.FileName : _model.Metadata.Title;
        public string Artist => _model.Metadata is null ? _model.FileName : _model.Metadata.Artist;
        public bool IsCorrupted { get; init; } //_model.IsCorrupted;
        public string Album { get; init; } //_model.Album ?? string.Empty;
        public string Path { get; init; } // _model.Path;
        public string TimeTotal { get; init; }
        //{
        //    get
        //    {
        //        if (_model.IsCorrupted)
        //        {
        //            return _model.FileName
        //                ?? _model.Title
        //                ?? "-";
        //        }

        //        return _model.Title
        //            ?? _model.FileName
        //            ?? "-";
        //    }
        //}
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
        public PlaylistItemViewModel(
            AudioFile model,
            bool isCorrupted
        )
        {
            _model = model;
            IsCorrupted = isCorrupted;
            //Artist = model.Metadata.Artist ?? model.Path;
            //Album  = model.Album ?? string.Empty;
            //Path = model.Path;
            //TimeTotal = $"{model.Duration.Hours * 60 + model.Duration.Minutes}:{model.Duration.Seconds:D2}";
            //Title = model.Title ?? model.FileName ?? "-";
        }
    }
}
