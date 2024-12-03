using PiggyAudioPlayer.Desktop.Wpf.Models.AudioFileMetadata;
using System.IO;

namespace PiggyAudioPlayer.Desktop.Wpf.Infrastructure.Repositories
{
    public class AudioFileMetadataRepository : IAudioFileMetadataRepository
    {
        public async Task<AudioFileMetadata> GetAudioFileMetadataAsync(string path)
        {
            return await Task.Run(() => GetAudioFileMetadata(path));
        }

        public async Task<List<AudioFileMetadata>> GetAudioFilesMetadataByPathsAsync(IEnumerable<string> paths)
        {
            var result = new List<AudioFileMetadata>();

            foreach (var path in paths)
            {
                var item = await GetAudioFileMetadataAsync(path);
                await Task.Run(() => result.Add(item));
            }

            return result;
        }

        private AudioFileMetadata GetAudioFileMetadata(string path)
        {
            try
            {
                var tags = TagLib.File.Create(path);

                if (tags is null)
                {
                    return new AudioFileMetadata(path, Path.GetFileName(path));
                }

                var metadata = new AudioFileMetadata(
                    path: path,
                    fileName: Path.GetFileName(path),
                    title: tags.Tag.Title,
                    artist: tags.Tag.Performers.Length > 0 ? tags.Tag.Performers[0] : null, // check here for more
                    album: tags.Tag.Album,
                    duration: tags.Properties.Duration,
                    description: tags.Properties.Description,
                    audioChannels: tags.Properties.AudioChannels,
                    audioSampleRate: tags.Properties.AudioSampleRate,
                    audioBitrate: tags.Properties.AudioBitrate,
                    bitsPerSample: tags.Properties.BitsPerSample);

                return metadata;
            }
            catch(Exception e)
            {
                return new AudioFileMetadata(path, true, e.Message, e.GetType().FullName);
                //throw;
            }
            
        }
    }
}
