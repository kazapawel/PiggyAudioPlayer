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
        public string Title => model.IsCorrupted ? model.FileName : model.Title ?? model.FileName;
        public string Artist => model.IsCorrupted ? model.ExceptionName : model.Artist ?? model.Path;
        public string Album => model.Album ?? String.Empty;
        public string Path => model.Path;
        public string TimeTotal => $"{model.Duration.Hours * 60 + model.Duration.Minutes}:{model.Duration.Seconds:D2}";
        public string FileProperties => model.IsCorrupted ? model.ErrorMessage : $"{model.Description} | {(model.AudioChannels > 1 ? "stereo" : "mono")} | {model.AudioSampleRate} Hz | {model.BitsPerSample}";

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
