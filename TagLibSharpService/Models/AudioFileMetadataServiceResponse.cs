//namespace TagLibSharpService.Models
//{
//    public class AudioFileMetadataServiceResponse
//    {
//        /// <summary>
//        ///     Audio file's path.
//        /// </summary>
//        public string Path { get; }

//        /// <summary>
//        ///     TagLib.File.Create() is null then false.
//        /// </summary>
//        public bool Ok { get; } // lol

//        /// <summary>
//        ///     Metadata asociated with audio file.
//        /// </summary>
//        public AudioFileMetadata AudioFileMetadata { get; }

//        public string ErrorMessage { get; }
//        public string ExceptionName { get; }

//        public AudioFileMetadataServiceResponse(
//            string path,
//            bool ok,
//            AudioFileMetadata metadata = null,
//            string errorMessage = null,
//            string exceptionName = null
//        )
//        {
//            Path = path;
//            Ok = ok;
//            AudioFileMetadata = metadata;
//            ErrorMessage = errorMessage;
//            ExceptionName = exceptionName;
//        }
//    }
//}
