using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Models;
using TagLib.Matroska;

namespace PiggyAudioPlayer.Infrastructure
{
    public class AudioFileMetadataService : IAudioFileMetadataService
    {
        // TO DO: inject via ctor
        private readonly HashSet<string> _extensions =
            [
                ".mp3",
                ".wav",
                ".aiff",
                ".sami",
                ".smi",
                ".m4a",
                ".m4v",
                ".mov",
                ".mp4",
                ".avi",
                ".aac",
                ".adts",
                ".asf",
                ".wma",
                ".wmv",
                ".3g2",
                ".3gp",
                ".3gp2",
                ".3gpp"
            ];

        public ServiceResult<AudioFileMetadata> GetAudioFileMetadata(string path)
        {
            try
            {
                var tags = TagLib.File.Create(path);

                if (tags is null)
                {
                    return ServiceResult<AudioFileMetadata>.Failure(
                        errorMessage: "No metadata."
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
                    errorData: e.GetBaseException().Message // TO DO:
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

            return await Task.Run(() => GetAudioFilesMetadata(paths));


            // ========================================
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

        private string[] GetAll(IEnumerable<string> paths)
        {
            var result = new List<ServiceResult<AudioFileMetadata>>();

            // first files from root directory then from subdirectories
            foreach (var path in paths)
            {
                if (!Path.Exists(path))
                {
                    var file = new AudioFileMetadata(
                        path:  path,
                    );

                    result.Add(ServiceResult.Failure(
                        
                        )
                }
                    continue;

                if (Directory.Exists(path))
                {
                    // TO DO: what if exception happens here?
                    // gets all items from this directory and it's subdirectories
                    foreach (var file in GetAll(Directory.GetFileSystemEntries(path)))
                    {
                        //if (_extensions.Contains(Path.GetExtension(file)))
                        files.Add(file);
                    }
                }

                // if no directory just add files
                else
                    files.Add(path);
            }

            return [.. files];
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
