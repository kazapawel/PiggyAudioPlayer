//using PiggyAudioPlayer.Core.Abstractions;

//namespace PiggyAudioPlayer.Infrastructure
//{
//    public class FileEnumerator : IFileEnumerator
//    {
//        // TO DO: inject via ctor
//        private readonly HashSet<string> _extensions =
//            [
//                ".mp3",
//                ".wav",
//                ".aiff",
//                ".sami",
//                ".smi",
//                ".m4a",
//                ".m4v",
//                ".mov",
//                ".mp4",
//                ".avi",
//                ".aac",
//                ".adts",
//                ".asf",
//                ".wma",
//                ".wmv",
//                ".3g2",
//                ".3gp",
//                ".3gp2",
//                ".3gpp"
//            ];

//        public async Task<string[]> GetSupportedFilesAsync(IEnumerable<string> paths)
//        {
//            // TO DO: result type
//            return await Task.Run(() => GetAllFilesPaths(paths));
//        }

//        private string[] GetAllFilesPaths(IEnumerable<string> paths)
//        {
//            var files = new List<string>();

//            // first files from root directory then from subdirectories
//            foreach (var path in paths)
//            {
//                if (!Path.Exists(path))
//                    continue;

//                if (Directory.Exists(path))
//                {
//                    // TO DO: what if exception happens here?
//                    // gets all items from this directory and it's subdirectories
//                    foreach (var file in GetAllFilesPaths(Directory.GetFileSystemEntries(path)))
//                    {
//                        if( _extensions.Contains(Path.GetExtension(file)))
//                            files.Add(file);
//                    }
//                }

//                // if no directory just add files
//                else
//                    files.Add(path);
//            }

//            return [.. files];
//        }

//        // TO DO: leave it for now
//        //public IEnumerable<string> EnumerateFiles(IEnumerable<string> paths)
//        //{
//        //    foreach (var path in paths)
//        //    {
//        //        if (!Path.Exists(path))
//        //            continue;

//        //        if (Directory.Exists(path))
//        //        {
//        //            foreach (var file in EnumerateFiles(Directory.GetFileSystemEntries(path)))
//        //                yield return file;
//        //        }
//        //        else
//        //        {
//        //            yield return path;
//        //        }
//        //    }
//        //}

//    }
//}
