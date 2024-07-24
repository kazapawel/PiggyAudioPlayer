using PiggyAudioPlayer.Desktop.Wpf.Models;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    /// <summary>
    ///     View model class for audio file in playlist. 
    /// </summary>
    public class PlaylistItemViewModel : ViewModelBase
    {
        #region PRIVATE MEMBERS

        private AudioFileDto model;
        private bool isAudioFilePlaying;

        #endregion

        #region PUBLIC PROPERTIES

        public bool IsCorrupted => model.IsCorrupted;
        public string Title => model.Title ?? model.FileName;
        public string Artist => model.Artist ?? model.Path;
        public string Album => model.Album ?? String.Empty;

        public string Path => model.Path;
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
        ///     Default constructor.
        /// </summary>
        public PlaylistItemViewModel(AudioFileDto audioFileDto)
        {
            model = audioFileDto;
        }

    }
}
