//namespace TagLibSharpService
//{
//    public class AudioFileMetadataService
//    {
//        public async Task<AudioFileMetadataServiceResponse> GetAudioFileMetadataAsync(string path)
//        {
//            return await Task.Run(() => GetAudioFileMetadata(path));
//        }

//        public async Task<List<AudioFileMetadataServiceResponse>> GetMultipleAudioFilesMetadataAsync(IEnumerable<string> paths)
//        {
//            var result = new List<AudioFileMetadataServiceResponse>();

//            foreach (var path in paths)
//            {
//                var item = await GetAudioFileMetadataAsync(path);
//                await Task.Run(() => result.Add(item));
//            }

//            return result;
//        }

//        private AudioFileMetadataServiceResponse GetAudioFileMetadata(string path)
//        {
//            try
//            {
//                var tags = TagLib.File.Create(path);

//                if (tags is null)
//                    return new AudioFileMetadataServiceResponse(path, false);

//                var metadata = new AudioFileMetadata(
//                    fileName: tags.Name,
//                    title: tags.Tag.Title,
//                    artist: tags.Tag.Performers.Length > 0 ? tags.Tag.Performers[0] : null, // check here for more
//                    album: tags.Tag.Album,
//                    duration: tags.Properties.Duration,
//                    description: tags.Properties.Description,
//                    audioChannels: tags.Properties.AudioChannels,
//                    audioSampleRate: tags.Properties.AudioSampleRate,
//                    audioBitrate: tags.Properties.AudioBitrate,
//                    bitsPerSample: tags.Properties.BitsPerSample
//                );

//                return new AudioFileMetadataServiceResponse(path, true, metadata);
//            }
//            catch (Exception e)
//            {
//                return new AudioFileMetadataServiceResponse(
//                    path: path,
//                    ok: false,
//                    metadata: null,
//                    errorMessage: e.Message,
//                    exceptionName: e.GetType().FullName
//                );
//            }
//        }
//    }
//}
