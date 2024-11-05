using System.Collections;

namespace TagLibSharpService
{
    public class TagLibSharpAudioFileService
    {
        public static async Task<AudioFileMetadata> GetAudioFileMetadataAsync(string path)
        {
            return await Task.Run(() => GetAudioFileMetadata(path));
        }

        public static async Task<List<AudioFileMetadata>> GetMultipleAudioFilesMetadataAsync(IEnumerable<string> paths)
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
            var tags = TagLib.File.Create(path);
            //var fileName = Path.GetFileName(path);

            //return new AudioFileMetadata(
            //    path: path,
            //    fileName: fileName,
            //    title: tags?.Tag.Title ?? fileName,
            //    artist: tags?.Tag.Performers.Length > 0 ? tags?.Tag.Performers[0] : null,
            //    album: tags?.Tag.Album,
            //    duration: tags != null ? tags.Properties.Duration : TimeSpan.Zero,
            //    description: tags?.Properties.Description,
            //    audioChannels: tags != null ? tags.Properties.AudioChannels : 0,
            //    audioSampleRate: tags != null ? tags.Properties.AudioSampleRate : 0,
            //    bitsPerSample: tags != null ? tags.Properties.BitsPerSample == 0 ? tags.Properties.AudioBitrate : tags.Properties.BitsPerSample : 0
            //);
            if(tags is null)
                throw new 
            return new AudioFileMetadata(
                path: path,
                fileName: fileName,
                title: tags?.Tag.Title,
                artist: tags?.Tag.Performers.Length > 0 ? tags?.Tag.Performers[0] : null,
                album: tags?.Tag.Album,
                duration: tags != null ? tags.Properties.Duration : TimeSpan.Zero,
                description: tags?.Properties.Description,
                audioChannels: tags != null ? tags.Properties.AudioChannels : 0,
                audioSampleRate: tags != null ? tags.Properties.AudioSampleRate : 0,
                audioBitrate: tags != nulltags.Properties.AudioBitrate,
                bitsPerSample: tags != null ? tags.Properties.BitsPerSample == 0 
                    ? tags.Properties.AudioBitrate : tags.Properties.BitsPerSample : 0
            );
        }
    }
}
