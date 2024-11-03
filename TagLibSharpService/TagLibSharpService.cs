namespace TagLibSharpService
{
    public class TagLibSharpService
    {
        public static async Task<AudioFileMetadata> GetAudioFileMetadataAsync(string path)
        {
            return await Task.Run(() => GetAudioFileMetadata(path));
        }

        public static async Task<List<AudioFileMetadata>> GetMultipleAudioFilesMetadataAsync(string[] paths)
        {
            var result = new List<AudioFileMetadata>();

            foreach (var path in paths)
            {
                var item = await GetAudioFileMetadataAsync(path);
                await Task.Run(() => result.Add(item));
            }

            return result;
        }

        public static AudioFileMetadata GetAudioFileMetadata(string path)
        {
            string errorMessage = null;
            string exceptionName = null;
            var isCorrupted = false;
            TagLib.File tags = null;

            var fileName = System.IO.Path.GetFileName(path);

            // creates TagLib instance
            try
            {
                tags = TagLib.File.Create(path);

                // TO DO: if tags is null

                var audioFile = new AudioFileMetadata(
                    path: path,
                    fileName: fileName,
                    title: tags?.Tag.Title ?? fileName,
                    artist: tags?.Tag.Performers.Length > 0 ? tags?.Tag.Performers[0] : null,
                    album: tags?.Tag.Album,
                    duration: tags != null ? tags.Properties.Duration : TimeSpan.Zero,
                    description: tags?.Properties.Description,
                    audioChannels: tags != null ? tags.Properties.AudioChannels : 0,
                    audioSampleRate: tags != null ? tags.Properties.AudioSampleRate : 0,
                    bitsPerSample: tags != null ? tags.Properties.BitsPerSample == 0 ? tags.Properties.AudioBitrate : tags.Properties.BitsPerSample : 0
                );

                return audioFile;
            }
            catch (Exception e)
            {
            }
            // TO DO: throw IsCorruptedException with error message
        }
    }
}
