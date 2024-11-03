//using PiggyAudioPlayer.Desktop.Wpf.Model.AudioFile;
//;

//namespace PiggyAudioPlayer.Desktop.Wpf.Model.Infrastructure
//{
//    public class TagLibService
//    {
//        public static async Task<AudioFileDto> CreateAudioFileAsync(string path)
//        {
//            return await Task.Run(() => CreateAudioFile(path));
//        }

//        public static async Task<List<AudioFileDto>> CreateAudioFilesAsync(string[] paths)
//        {
//            var result = new List<AudioFileDto>();

//            foreach (var path in paths)
//            {
//                var item = await CreateAudioFileAsync(path);
//                await Task.Run(() => result.Add(item));
//            }

//            return result;
//        }

//        // quick and dirty...
//        public static AudioFileDto CreateAudioFile(string path)
//        {
//            string errorMessage = null;
//            string exceptionName = null;
//            var isCorrupted = false;
//            File tags = null;

//            var fileName = System.IO.Path.GetFileName(path);

//            // creates TagLib instance
//            try
//            {
//                tags = File.Create(path);

//                // TO DO: if tags is null

//                var audioFile = new AudioFileMetadata(
//                    //id: id,
//                    path: path,
//                    fileName: fileName,
//                    title: tags?.Tag.Title ?? fileName,
//                    artist: tags?.Tag.Performers.Length > 0 ? tags?.Tag.Performers[0] : null,
//                    album: tags?.Tag.Album,
//                    duration: tags != null ? tags.Properties.Duration : TimeSpan.Zero,
//                    description: tags?.Properties.Description,
//                    audioChannels: tags != null ? tags.Properties.AudioChannels : 0,
//                    audioSampleRate: tags != null ? tags.Properties.AudioSampleRate : 0,
//                    bitsPerSample: tags != null ? tags.Properties.BitsPerSample == 0 ? tags.Properties.AudioBitrate : tags.Properties.BitsPerSample : 0,
//                    isCorrupted: isCorrupted,
//                    errorMessage: errorMessage,
//                    exceptionName: exceptionName
//                );

//                return audioFile;
//            }
//            catch (Exception e)
//            {
//                var audioFile = new AudioFileDto(
//                    path: path,
//                    fileName: fileName,
//                    title: fileName,
//                    isCorrupted: true,
//                    errorMessage:e.Message,
//                    exceptionName: e.GetType().FullName
//                );

//                return audioFile;
//            }
//            // TO DO: throw IsCorruptedException with error message
//        }
//    }
//}
