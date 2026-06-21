namespace PiggyAudioPlayer.Core.Models
{
    public class AudioFileResult
    {
        public bool IsSuccess { get; init; }
        public AudioFile? Data { get; init; }
        public AudioFileFailureContext? FailureContext { get; init; }

        private AudioFileResult(
            bool isSuccess,
            AudioFile data,
            AudioFileFailureContext? context = default
        )
        {
            IsSuccess = isSuccess;
            Data = data;
            FailureContext = context;
        }

        public static AudioFileResult Success(AudioFile data) => new(true, data);

        public static AudioFileResult Failure(
            AudioFile data,
            AudioFileFailureContext context
        ) => new(false, data, context);

        public sealed record AudioFileFailureContext(
            string Path,
            string Error,
            AudioFileMetadataFailureReason Reason,
            object? Metadata
        );

        public enum AudioFileMetadataFailureReason
        {
            Exception,
            PathNotExists,
            FileTypeNotSupported,
            NoMetadata,
            MetadataCorrupted,
            MetadataNotSupported
        }
    }
}
