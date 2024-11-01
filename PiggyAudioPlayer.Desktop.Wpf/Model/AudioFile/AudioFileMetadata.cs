namespace PiggyAudioPlayer.Desktop.Wpf.Model.AudioFile
{
    public class AudioFileMetadata
    {
        #region PUBLIC PROPERTIES

        /// <summary>
        ///     Unique identifier.
        /// </summary>
        //public int Id { get; }

        /// <summary>
        ///     Audio file's path.
        /// </summary>
        public string Path { get; }

        /// <summary>
        ///     Audio file's name ex: audiofile.wav
        /// </summary>
        public string FileName { get; }

        /// <summary>
        ///     True if file is corrupted or is not an audio file or is not supported by player.
        /// </summary>
        public bool IsCorrupted { get; }

        /// <summary>
        ///     Audio's title. If title is not set gets file's name.
        /// </summary>
        public string Title { get; }

        /// <summary>
        ///     Audio's artist.
        /// </summary>
        public string Artist { get; }

        /// <summary>
        ///     Audio's album title.
        /// </summary>
        public string Album { get; }

        /// <summary>
        ///     Audio file's duration time.
        /// </summary>
        public TimeSpan Duration { get; }

        public string Description { get; }
        public int AudioChannels { get; }
        public int AudioSampleRate { get; }
        public int BitsPerSample { get; }

        public string ErrorMessage { get; }
        public string ExceptionName { get; }

        #endregion

        #region CONSTRUCTORS

        /// <summary>
        ///     Default constructor.
        /// </summary>
        public AudioFileMetadata(
            //int id,
            string path,
            string fileName,
            bool isCorrupted,
            string title,
            string artist,
            string album,
            TimeSpan duration,
            string description,
            int audioChannels,
            int audioSampleRate,
            int bitsPerSample,
            string errorMessage,
            string exceptionName
        )
        {
            //Id = id;
            Path = path;
            FileName = fileName;
            IsCorrupted = isCorrupted;
            Title = title;
            Artist = artist;
            Album = album;
            Duration = duration;
            Description = description;
            AudioChannels = audioChannels;
            AudioSampleRate = audioSampleRate;
            BitsPerSample = bitsPerSample;
            ErrorMessage = errorMessage;
            ExceptionName = exceptionName;
        }

        public AudioFileMetadata(
            string path,
            string fileName,
            string title,
            bool isCorrupted,
            string errorMessage,
            string exceptionName
        )
        {
            Path = path;
            FileName = fileName;
            Title = title;
            IsCorrupted = isCorrupted;
            ErrorMessage = errorMessage;
            ExceptionName = exceptionName;
        }

        #endregion
    }
}
