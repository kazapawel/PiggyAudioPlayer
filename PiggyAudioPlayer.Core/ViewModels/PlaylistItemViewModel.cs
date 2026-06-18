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

        private readonly AudioFileMetadata _model;
        private bool isPlaying;

        #endregion
        #region PUBLIC PROPERTIES

        public bool IsCorrupted { get; init; } //_model.IsCorrupted;
        public string Artist { get; init; } //_model.IsCorrupted ? _model.ErrorMessage : _model.Artist ?? _model.Path;
        public string Album { get; init; } //_model.Album ?? string.Empty;
        public string Path { get; init; } // _model.Path;
        public string TimeTotal { get; init; }
        public string Title { get; init; }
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
        public PlaylistItemViewModel(AudioFileMetadata model)
        {
            IsCorrupted = false;
            Artist = model.IsCorrupted ? model.ErrorMessage : model.Artist ?? model.Path;
            Album  = model.Album ?? string.Empty;
            Path = model.Path;
            TimeTotal = $"{model.Duration.Hours * 60 + model.Duration.Minutes}:{model.Duration.Seconds:D2}";
            Title = model.Title ?? model.FileName ?? "-";
        }

        public PlaylistItemViewModel(
            string path
            )
        {
            IsCorrupted = true;
            Title = path;
            Path = path;
        }
    }
}
