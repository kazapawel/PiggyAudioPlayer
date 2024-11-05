namespace TagLibSharpService
{
    public class AudioFileServiceResponse
    {
        public bool Ok { get; } // lol
        public AudioFileMetadata AudioFileMetadata { get; }

        public AudioFileServiceResponse(bool ok, AudioFileMetadata metadata = null)
        {
            Ok = ok;
            AudioFileMetadata = metadata;
        }
    }
}
