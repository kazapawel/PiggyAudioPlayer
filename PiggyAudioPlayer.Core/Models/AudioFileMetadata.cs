namespace PiggyAudioPlayer.Core.Models
{
    public record AudioFileMetadata
    {
        public AudioFileMetadata(string title, string artist, string album, TimeSpan duration, string description, int audioChannels, int audioSampleRate, int audioBitrate, int bitsPerSample)
        {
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

        /// <summary>
        ///     Audio's title. If title is not set gets file's name.
        /// </summary>
        public string Title { get; init; }

        /// <summary>
        ///     Audio's artist.
        /// </summary>
        public string Artist { get; init; }

        /// <summary>
        ///     Audio's album title.
        /// </summary>
        public string Album { get; init; }

        /// <summary>
        ///     Audio file's duration time.
        /// </summary>
        public TimeSpan Duration { get; init; }

        /// <summary>
        ///     For example: 'MPEG Version 1 Audio, Layer 3'.
        /// </summary>
        public string Description { get; init; }
        public int AudioChannels { get; init; }
        public int AudioSampleRate { get; init; }
        public int AudioBitrate { get; init; }
        public int BitsPerSample { get; init; }

        /// <summary>
        ///     Default constructor.
        /// </summary>
        //public AudioFileMetadata(
        //    string path,
        //    string fileName,
        //    string title,
        //    string artist,
        //    string album,
        //    TimeSpan duration,
        //    string description,
        //    int audioChannels,
        //    int audioSampleRate,
        //    int audioBitrate,
        //    int bitsPerSample
        //)
        //{
        //    Title = title;
        //    Artist = artist;
        //    Album = album;
        //    Duration = duration;
        //    Description = description;
        //    AudioChannels = audioChannels;
        //    AudioSampleRate = audioSampleRate;
        //    AudioBitrate = audioBitrate;
        //    BitsPerSample = bitsPerSample;
        //}
    }
}
