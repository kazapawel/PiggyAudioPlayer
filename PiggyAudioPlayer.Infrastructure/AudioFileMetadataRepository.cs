using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Models;

namespace PiggyAudioPlayer.Infrastructure
{
    public class AudioFileMetadataRepository : IAudioFileMetadataService
    {
        public async Task<AudioFileMetadata> GetAudioFileMetadataAsync(string path)
        {
            return await Task.Run(() => GetAudioFileMetadata(path));
        }

        public async Task<List<AudioFileMetadata>> GetAudioFilesMetadataByPathsAsync(IEnumerable<string> paths)
        {
            //var semaphore = new SemaphoreSlim(Environment.ProcessorCount);

            //var tasks = paths.Select(async path =>
            //{
            //    await semaphore.WaitAsync();

            //    try
            //    {
            //        return await GetAudioFileMetadataAsync(path);
            //    }
            //    finally
            //    {
            //        semaphore.Release();
            //    }
            //});
            var tasks = paths.Select(async path =>
            {
                return await GetAudioFileMetadataAsync(path);
            });

            var results = await Task.WhenAll(tasks);

            return [.. results];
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
            catch (Exception e)
            {
                return new AudioFileMetadata(path, true, e.Message, e.GetType().FullName);
                //throw;
            }

        }
    }
}
