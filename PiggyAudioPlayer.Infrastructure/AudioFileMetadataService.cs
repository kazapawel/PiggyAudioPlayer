using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Models;
using TagLib.Matroska;

namespace PiggyAudioPlayer.Infrastructure
{
    public class AudioFileMetadataService : IAudioFileMetadataService
    {
        public ServiceResult<AudioFileMetadata> GetAudioFileMetadata(string path)
        {
            try
            {
                var tags = TagLib.File.Create(path);

                if (tags is null)
                {
                    return ServiceResult<AudioFileMetadata>.Failure(
                        errorMessage: "No metadata"
                    );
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

                return ServiceResult<AudioFileMetadata>.Success(
                    data: metadata
                );
            }
            catch (Exception e)
            {
                return ServiceResult<AudioFileMetadata>.Failure(
                    errorMessage: "Exception while getting metadata"
                    //errorData: e // TO DO:
                );
            }
        }

        public List<ServiceResult<AudioFileMetadata>> GetAudioFilesMetadata(IEnumerable<string> paths)
        {

            var result = new List<ServiceResult<AudioFileMetadata>>();

            foreach (var path in paths)
            {
                result.Add(GetAudioFileMetadata(path));
            }

            //var results = await Task.WhenAll(tasks);

            return result;
        }

        public async Task<ServiceResult<AudioFileMetadata>> GetAudioFileMetadataAsync(string path)
        {
            try
            {
                var tags = await Task.Run(() => TagLib.File.Create(path));

                if (tags is null)
                {
                    return ServiceResult<AudioFileMetadata>.Failure(
                        errorMessage: "No metadata"
                    );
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

                return ServiceResult<AudioFileMetadata>.Success(
                    data: metadata
                );
            }
            catch (Exception e)
            {
                return ServiceResult<AudioFileMetadata>.Failure(
                    errorMessage: "Exception while getting metadata",
                    errorData: e // TO DO:
                );
            }
        }

        public async Task<List<ServiceResult<AudioFileMetadata>>> GetAudioFilesMetadataAsync(IEnumerable<string> paths)
        {
            //var result = new List<ServiceResult<AudioFileMetadata>>();

            //foreach (var path in paths)
            //{
            //    result.Add(await Task.Run(() => GetAudioFilesMetadata(path)));
            //}

            var result = await Task.Run(() => GetAudioFilesMetadata(paths));

            //var results = await Task.WhenAll(tasks);

            return result;
            //var result = new List<ServiceResult<AudioFileMetadata>>();

            //foreach (var path in paths)
            //{
            //    result.Add(await GetAudioFileMetadataAsync(path));
            //}

            ////var results = await Task.WhenAll(tasks);

            //return result;

            //var bag = new ConcurrentBag<>
            //try
            //{

            //}
            //catch (Exception e)
            //{
            //    return 
            //    throw;
            //}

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

            //var tasks = paths.Select(async path =>
            //{
            //    return await Task.Run(() => GetMetadata(path));
            //});

            //var results = await Task.WhenAll(tasks);

            //return [.. results];
        }



        private ServiceResult<AudioFileMetadata> GetMetadata(string path)
        {
            try
            {
                var tags = TagLib.File.Create(path);

                if (tags is null)
                {
                    return ServiceResult<AudioFileMetadata>.Failure(
                        errorMessage: "No metadata"
                    );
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

                return ServiceResult<AudioFileMetadata>.Success(
                    data: metadata
                );
            }
            catch (Exception e)
            {
                return ServiceResult<AudioFileMetadata>.Failure(
                    errorMessage: "Exception while getting metadata",
                    errorData: e // TO DO:
                );
            }
        }
        //private async Task<TagLib.File> GetMetadataAsync(string path)
        //{
        //    try
        //    {
        //        var tags = await Task.Run(() => TagLib.File.Create(path));


        //        {
        //            return new AudioFileMetadata(path, Path.GetFileName(path));
        //        }

        //        var metadata = new AudioFileMetadata(
        //            path: path,
        //            fileName: Path.GetFileName(path),
        //            title: tags.Tag.Title,
        //            artist: tags.Tag.Performers.Length > 0 ? tags.Tag.Performers[0] : null, // check here for more
        //            album: tags.Tag.Album,
        //            duration: tags.Properties.Duration,
        //            description: tags.Properties.Description,
        //            audioChannels: tags.Properties.AudioChannels,
        //            audioSampleRate: tags.Properties.AudioSampleRate,
        //            audioBitrate: tags.Properties.AudioBitrate,
        //            bitsPerSample: tags.Properties.BitsPerSample);

        //        return metadata;
        //    }
        //    catch (Exception e)
        //    {
        //        return new AudioFileMetadata(path, true, e.Message, e.GetType().FullName);
        //        //throw;
        //    }

        //}
    }
}
