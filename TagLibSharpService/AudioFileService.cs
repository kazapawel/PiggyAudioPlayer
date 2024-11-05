namespace TagLibSharpService
{
    public class AudioFileService
    {
        public static async Task<AudioFileServiceResponse> GetAudioFileMetadataAsync(string path)
        {
            return await Task.Run(() => GetAudioFileMetadata(path));
        }

        public static async Task<List<AudioFileServiceResponse>> GetMultipleAudioFilesMetadataAsync(IEnumerable<string> paths)
        {
            var result = new List<AudioFileServiceResponse>();

            foreach (var path in paths)
            {
                var item = await GetAudioFileMetadataAsync(path);
                await Task.Run(() => result.Add(item));
            }

            return result;
        }

        public static AudioFileServiceResponse GetAudioFileMetadata(string path)
        {
            try
            {
                var tags = TagLib.File.Create(path);

                if (tags is null)
                    return new AudioFileServiceResponse(path, false);

                var metadata = new AudioFileMetadata(
                    fileName: tags.Name,
                    title: tags.Tag.Title,
                    artist: tags.Tag.Performers.Length > 0 ? tags.Tag.Performers[0] : null, // check here for more
                    album: tags.Tag.Album,
                    duration: tags.Properties.Duration,
                    description: tags.Properties.Description,
                    audioChannels: tags.Properties.AudioChannels,
                    audioSampleRate: tags.Properties.AudioSampleRate,
                    audioBitrate: tags.Properties.AudioBitrate,
                    bitsPerSample: tags.Properties.BitsPerSample
                );

                return new AudioFileServiceResponse(path, true, metadata);
            }
            catch(Exception e)
            {
                return new AudioFileServiceResponse(path, false, null, e.Message, e.GetType().FullName);
            }
        }
    }
}
