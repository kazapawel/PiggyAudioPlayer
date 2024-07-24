namespace PiggyAudioPlayer.Desktop.Wpf.Models
{
    public class AudioFileDto
    {
        #region PUBLIC PROPERTIES

        /// <summary>
        ///     Unique identifier.
        /// </summary>
        public int Id { get; }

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
        public bool IsCorrupted { get; set; }

        /// <summary>
        ///     Audio's title. If title is not set gets file's name.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        ///     Audio's artist.
        /// </summary>
        public string Artist { get; set; }

        /// <summary>
        ///     Audio's album title.
        /// </summary>
        public string Album { get; set; }

        /// <summary>
        ///     Audio file's duration time.
        /// </summary>
        public TimeSpan Duration { get; set; }

        public string Description { get; set; }
        public int AudioChannels { get; set; }
        public int AudioSampleRate { get; set; }
        public int BitsPerSample { get; set; }

        #endregion

        #region CONSTRUCTORS

        /// <summary>
        ///     Default constructor.
        /// </summary>
        public AudioFileDto(
            int id,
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
            int bitsPerSample
        )
        {
            Id = id;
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
        }

        #endregion
    }
}
