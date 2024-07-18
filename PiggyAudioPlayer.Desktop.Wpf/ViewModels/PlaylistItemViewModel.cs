namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    /// <summary>
    /// View model class for audio file in playlist. 
    /// </summary>
    public class PlaylistItemViewModel : ViewModelBase
    {
        #region PRIVATE MEMBERS

        //private AudioFile model;
        private bool isAudioFilePlaying;

        #endregion

        #region PUBLIC PROPERTIES

        ///// <summary>
        ///// Get's track's corruption state.
        ///// </summary>
        //public bool IsCorrupted => model.IsCorrupted;

        /// <summary>
        /// Get's track path.
        /// </summary>
        public string Path { get; set; } = "C:/mos.mp3";

        /// <summary>
        /// Gets track's title.
        /// </summary>
        public string Title => "Track title";//=> model.Title;

        /// <summary>
        /// Gets track's artist.
        /// </summary>
        public string Artist => "Artist";// => model.Artist;

        /// <summary>
        /// Gets album that track is from.
        /// </summary>
        public string Album => "Album";

        /// <summary>
        /// Total time in string format.
        /// </summary>
        public string TimeTotal => "time-total";//$"{model.Duration.Hours * 60 + model.Duration.Minutes}:{model.Duration.Seconds:D2}";

        //public string FileProperties => $"{model.Description} | {(model.AudioChannels > 1 ? "stereo" : "mono")} | {model.AudioSampleRate} Hz | {model.BitsPerSample}";
        public string FileProperties => "MPEG Version 1 Audio, Layer 3 | stereo | 48000 Hz | 160";

        ///// <summary>
        ///// Flag for icon display
        ///// </summary>
        //public bool IsAudioFilePlaying
        //{
        //    get => isAudioFilePlaying;
        //    set
        //    {
        //        if (isAudioFilePlaying != value)
        //        {
        //            isAudioFilePlaying = value;
        //            OnPropertyChanged(nameof(IsAudioFilePlaying));
        //        }
        //    }
        //}

        #endregion

        /// <summary>
        /// Constructor which creates new AudioFile model based on path.
        /// </summary>
        public PlaylistItemViewModel()
        {
            //model = new AudioFile(path);
        }

    }
}
