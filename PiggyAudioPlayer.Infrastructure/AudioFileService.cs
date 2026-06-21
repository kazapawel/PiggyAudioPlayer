using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Models;

namespace PiggyAudioPlayer.Infrastructure
{
    public class AudioFileService : IAudioFileService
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

        public async Task<List<AudioFileResult>> GetAudioFilesAsync(IEnumerable<string> paths)
        {
            return await Task.Run(() => GetAudioFiles(paths));
        }

        private List<AudioFileResult> GetAudioFiles(IEnumerable<string> paths)
        {
            var result = new List<AudioFileResult>();
            var subDirs = new List<string>();

            foreach (var path in paths)
            {
                // path is invalid
                if (!Path.Exists(path))
                {
                    var file = new AudioFile(
                        Path: path,
                        FileName: path
                    );

                    result.Add(AudioFileResult.Failure(
                        data: file,
                        context: new AudioFileResult.AudioFileFailureContext(
                            Reason: AudioFileResult.AudioFileMetadataFailureReason.PathNotExists,
                            Error: "Path do not exists"
                        )
                    ));

                    continue;
                }

                if (Directory.Exists(path))
                {
                    subDirs.Add(path);
                }

                else
                {
                    try
                    {
                        if (!_extensions.Contains(Path.GetExtension(path)))
                        {
                            var file = new AudioFile(
                                Path: path,
                                FileName: Path.GetFileName(path)
                            );

                            result.Add(AudioFileResult.Failure(
                                data: file,
                                context: new AudioFileResult.AudioFileFailureContext(
                                    Reason: AudioFileResult.AudioFileMetadataFailureReason.FileTypeNotSupported,
                                    Error: "File type not supported."
                                )
                            ));

                            continue;
                        }

                        var tags = TagLib.File.Create(path);

                        if (tags is null)
                        {
                            var file = new AudioFile(
                                Path: path,
                                FileName: Path.GetFileName(path)
                            );

                            result.Add(AudioFileResult.Failure(
                                data: file,
                                context: new AudioFileResult.AudioFileFailureContext(
                                    Reason: AudioFileResult.AudioFileMetadataFailureReason.NoMetadata,
                                    Error: "No metadata"
                                )
                            ));
                        }
                        else
                        {
                            var metadata = new AudioFileMetadata(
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

                            var file = new AudioFile(
                                Path: path,
                                FileName: Path.GetFileName(path),
                                Metadata: metadata
                            );

                            result.Add(AudioFileResult.Success(file));
                        }


                    }
                    catch(Exception e)
                    {
                        var file = new AudioFile(
                                Path: path,
                                FileName: Path.GetFileName(path)
                            );

                        result.Add(AudioFileResult.Failure(
                                data: file,
                                context: new AudioFileResult.AudioFileFailureContext(
                                    Reason: AudioFileResult.AudioFileMetadataFailureReason.Exception,
                                    Error: e.GetBaseException().Message,
                                    Metadata: e
                                )
                            ));
                    }

                }
            }

            // files from subdirectories
            foreach (var subDir in subDirs)
            {
                try
                {
                    // gets all items from this subdirectory and it's subdirectories
                    var all = Directory.GetFileSystemEntries(subDir);
                    result.AddRange(GetAudioFiles(all));
                }
                catch (Exception)
                {
                    // do not add content of this directory
                }
            }

            return result;
        }


        public ServiceResult<AudioFileMetadata> GetAudioFileMetadata(string path)
        {
            throw new NotImplementedException();
            //try
            //{
            //    var tags = TagLib.File.Create(path);

            //    if (tags is null)
            //    {
            //        return ServiceResult<AudioFileMetadata>.Failure(
            //            errorMessage: "No metadata."
            //        );
            //    }

            //    var metadata = new AudioFileMetadata(
            //        path: path,
            //        fileName: Path.GetFileName(path),
            //        title: tags.Tag.Title,
            //        artist: tags.Tag.Performers.Length > 0 ? tags.Tag.Performers[0] : null, // check here for more
            //        album: tags.Tag.Album,
            //        duration: tags.Properties.Duration,
            //        description: tags.Properties.Description,
            //        audioChannels: tags.Properties.AudioChannels,
            //        audioSampleRate: tags.Properties.AudioSampleRate,
            //        audioBitrate: tags.Properties.AudioBitrate,
            //        bitsPerSample: tags.Properties.BitsPerSample);

            //    return ServiceResult<AudioFileMetadata>.Success(
            //        data: metadata
            //    );
            //}
            //catch (Exception e)
            //{
            //    return ServiceResult<AudioFileMetadata>.Failure(
            //        errorMessage: "Exception while getting metadata",
            //        errorData: e.GetBaseException().Message // TO DO:
            //    );
            //}
        }

        public Task<ServiceResult<AudioFileMetadata>> GetAudioFileMetadataAsync(string path)
        {
            throw new NotImplementedException();
        }

        //public List<ServiceResult<AudioFileMetadata>> GetAudioFilesMetadata(IEnumerable<string> paths)
        //{
        //    var result = new List<ServiceResult<AudioFileMetadata>>();

        //    foreach (var path in paths)
        //    {
        //        result.Add(GetAudioFileMetadata(path));
        //    }

        //    return result;
        //}

        //public async Task<ServiceResult<AudioFileMetadata>> GetAudioFileMetadataAsync(string path)
        //{
        //    try
        //    {
        //        var tags = await Task.Run(() => TagLib.File.Create(path));

        //        if (tags is null)
        //        {
        //            return ServiceResult<AudioFileMetadata>.Failure(
        //                errorMessage: "No metadata"
        //            );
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

        //        return ServiceResult<AudioFileMetadata>.Success(
        //            data: metadata
        //        );
        //    }
        //    catch (Exception e)
        //    {
        //        return ServiceResult<AudioFileMetadata>.Failure(
        //            errorMessage: "Exception while getting metadata",
        //            errorData: e // TO DO:
        //        );
        //    }
        //}

        //public async Task<List<ServiceResult<AudioFileMetadata>>> GetAudioFilesAsync(IEnumerable<string> paths)
        //{

        //    //return await Task.Run(() => GetAudioFilesMetadata(paths));


        //    // ========================================
        //    //var semaphore = new SemaphoreSlim(Environment.ProcessorCount);

        //    //var tasks = paths.Select(async path =>
        //    //{
        //    //    await semaphore.WaitAsync();

        //    //    try
        //    //    {
        //    //        return await GetAudioFileMetadataAsync(path);
        //    //    }
        //    //    finally
        //    //    {
        //    //        semaphore.Release();
        //    //    }
        //    //});

        //    //var tasks = paths.Select(async path =>
        //    //{
        //    //    return await Task.Run(() => GetMetadata(path));
        //    //});

        //    //var results = await Task.WhenAll(tasks);

        //    //return [.. results];
        //}



        //private ServiceResult<AudioFileMetadata> GetMetadata(string path)
        //{
        //    try
        //    {
        //        var tags = TagLib.File.Create(path);

        //        if (tags is null)
        //        {
        //            return ServiceResult<AudioFileMetadata>.Failure(
        //                errorMessage: "No metadata"
        //            );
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

        //        return ServiceResult<AudioFileMetadata>.Success(
        //            data: metadata
        //        );
        //    }
        //    catch (Exception e)
        //    {
        //        return ServiceResult<AudioFileMetadata>.Failure(
        //            errorMessage: "Exception while getting metadata",
        //            errorData: e // TO DO:
        //        );
        //    }
        //}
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
