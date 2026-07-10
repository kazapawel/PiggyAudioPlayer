using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Models;

namespace PiggyAudioPlayer.Infrastructure
{
    public class AudioFileService : IAudioFileService
    {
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

        public List<AudioFileResult> GetAudioFiles(IEnumerable<string> paths)
        {
            var result = new List<AudioFileResult>();
            var subDirs = new List<string>();

            foreach (var path in paths)
            {
                // path is invalid
                if (!Path.Exists(path))
                {
                    var file = new AudioFile(Path: path);

                    result.Add(AudioFileResult.Failure(
                        data: file,
                        context: new AudioFileResult.AudioFileFailureContext(
                            Reason: AudioFileResult.AudioFileMetadataFailureReason.PathNotFound,
                            Error: "Path do not exists"
                        )
                    ));

                    continue;
                }

                if (Directory.Exists(path))
                {
                    // first add all files from current directory then subdirectory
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

                        using var tags = TagLib.File.Create(path);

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
                    var all = Directory.EnumerateFileSystemEntries(subDir);
                    result.AddRange(GetAudioFiles(all));
                }
                catch
                {
                    // do not add content of this directory
                }
            }

            return result;
        }
    }
}
