namespace TagLibSharpService
{
    public class AudioFileServiceResponse
    {
        /// <summary>
        ///     Audio file's path.
        /// </summary>
        public string Path { get; }

        /// <summary>
        ///     TagLib.File.Create() is null then false.
        /// </summary>
        public bool Ok { get; } // lol

        /// <summary>
        ///     Metadata asociated with audio file.
        /// </summary>
        public AudioFileMetadata AudioFileMetadata { get; }

        public AudioFileServiceResponse(bool ok, AudioFileMetadata metadata = null)
        {
            Ok = ok;
            AudioFileMetadata = metadata;
        }
    }
}
