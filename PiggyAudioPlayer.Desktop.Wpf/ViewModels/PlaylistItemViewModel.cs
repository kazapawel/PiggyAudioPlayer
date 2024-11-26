using PiggyAudioPlayer.Desktop.Wpf.Models.AudioFileMetadata;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    /// <summary>
    ///     View model class for audio file in playlist. 
    /// </summary>
    public class PlaylistItemViewModel : ViewModelBase
    {
        #region PRIVATE MEMBERS

        private AudioFileDto model;
        private bool isPlaying;

        #endregion
        #region PUBLIC PROPERTIES

        public bool IsCorrupted => model.IsCorrupted;
        public string Title => model.IsCorrupted ? model.FileName : model.Title ?? model.FileName;
        public string Artist => model.Artist;//model.IsCorrupted ? model.ExceptionName : model.Artist ?? model.Path;
        public string Album => model.Album ?? string.Empty;
        public string Path => model.Path;
        public string TimeTotal => $"{model.Duration.Hours * 60 + model.Duration.Minutes}:{model.Duration.Seconds:D2}";
        public string FileProperties => model.AudioSampleRate.ToString();//model.IsCorrupted ? model.ErrorMessage : $"{model.Description} | {(model.AudioChannels > 1 ? "stereo" : "mono")} | {model.AudioSampleRate} Hz | {model.BitsPerSample}";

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
            model = audioFileMetadata;
        }
    }
}
