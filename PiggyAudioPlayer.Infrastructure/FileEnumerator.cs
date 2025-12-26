using PiggyAudioPlayer.Core.Abstractions;

namespace PiggyAudioPlayer.Infrastructure
{
    public class FileEnumerator : IFileEnumerator
    {
        public string[] GetAllFilesPaths(IEnumerable<string> paths)
        {
            var files = new List<string>();

            // first files from root directory then from subdirectories
            foreach (var path in paths)
            {
                if (!Path.Exists(path))
                    continue;

                if (Directory.Exists(path) )
                {
                    // gets all items from this directory and it's subdirectories
                    foreach (var file in GetAllFilesPaths(Directory.GetFileSystemEntries(path)))
                        files.Add(file);
                }

                // if no directory just add files
                else
                    files.Add(path);
            }

            return [.. files];
        }

        // TO DO: leave it for now
        public IEnumerable<string> EnumerateFiles(IEnumerable<string> paths)
        {
            foreach (var path in paths)
            {
                if (!Path.Exists(path))
                    continue;

                if (Directory.Exists(path))
                {
                    foreach (var file in EnumerateFiles(Directory.GetFileSystemEntries(path)))
                        yield return file;
                }
                else
                {
                    yield return path;
                }
            }
        }
    }
}
