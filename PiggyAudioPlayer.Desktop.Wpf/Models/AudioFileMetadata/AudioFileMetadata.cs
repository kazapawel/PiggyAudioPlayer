namespace PiggyAudioPlayer.Desktop.Wpf.Models.AudioFileMetadata
{
    public class AudioFileMetadata
    {
        /// <summary>
        ///     Audio file's full path.
        /// </summary>
        public string Path { get; }

        /// <summary>
        ///     Audio file's name ex: audiofile.wav
        /// </summary>
        public string FileName { get; }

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

        /// <summary>
        ///     For example: 'MPEG Version 1 Audio, Layer 3'.
        /// </summary>
        public string Description { get; }
        public int AudioChannels { get; }
        public int AudioSampleRate { get; }
        public int AudioBitrate { get; }
        public int BitsPerSample { get; }

        public bool IsCorrupted { get; } // temporary solution
        public string ErrorMessage { get; } // temporary solution
        public string ExceptionName { get; } // temporary solution

        /// <summary>
        ///     Default constructor.
        /// </summary>
        public AudioFileMetadata(
            string path,
            string fileName,
            string title,
            string artist,
            string album,
            TimeSpan duration,
            string description,
            int audioChannels,
            int audioSampleRate,
            int audioBitrate,
            int bitsPerSample
        )
        {
            Path = path;
            FileName = fileName;
            Title = title;
            Artist = artist;
            Album = album;
            Duration = duration;
            Description = description;
            AudioChannels = audioChannels;
            AudioSampleRate = audioSampleRate;
            AudioBitrate = audioBitrate;
            BitsPerSample = bitsPerSample;
        }

        public AudioFileMetadata(
            string path,
            string fileName
        )
        {
            Path = path;
            FileName = fileName;
        }

        public AudioFileMetadata(
            string path,
            bool isCorrupted,
            string errorMessage,
            string exceptionName
        )
        {
            Path = path;
            IsCorrupted = isCorrupted;
            ErrorMessage = errorMessage;
            ExceptionName = exceptionName;
        }
    }
}
