using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.Models.AudioFileMetadata;
using PiggyAudioPlayer.Core.ViewModels;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class AddItemsAsyncCommand : CommandBaseAsync
    {
        private readonly IPlaylist<PlaylistItemViewModel> _playlistViewModel;
        private readonly IAudioFileMetadataRepository _metadataRepository;
        private readonly IFileEnumerator _fileEnumerator;
        private readonly ISupportedFileExtensionProvider _extensionProvider;

        // in the future this will be elsewhere 
        

        public AddItemsAsyncCommand(
            IPlaylist<PlaylistItemViewModel> playlistViewModel,
            IAudioFileMetadataRepository metadataRepository,
            IFileEnumerator fileEnumerator,
            ISupportedFileExtensionProvider extensionProvider
        )
        {
            _playlistViewModel = playlistViewModel;
            _metadataRepository = metadataRepository;
            _fileEnumerator = fileEnumerator;
            _extensionProvider = extensionProvider;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            try
            {
                if (parameter is not IEnumerable<string> paths)
                    return;

                _playlistViewModel.IsBusy = true;

                //var files = new string[] { "file_1.wav", "file_2.mp3", "file_3.mp4" };
                //var allFiles = await Task.Run(() => GetFiles(paths));
                
                var allFiles = _fileEnumerator.GetAllFilesPaths(paths);

                var supportedFiles = allFiles
                    .Where(x => _extensionProvider.SupportedFileExtensions.Contains(Path.GetExtension(x)));
                    
                if (supportedFiles is null || !supportedFiles.Any())
                        return;

                var audioFiles = await _metadataRepository.GetAudioFilesMetadataByPathsAsync(supportedFiles);
                
                foreach (var item in audioFiles)
                    _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(item));

            }
            catch (Exception)
            {
                // TO DO : error service
                throw;
            }
            finally
            {
                _playlistViewModel.IsBusy = false;
            }

        }

        #region FileHelpers - maybe put this into service

        /// <summary>
        ///     Gets all files paths from parent directory and all subdirectories.
        /// </summary>
        private List<string> GetFiles(IEnumerable<string> data)
        {
            var files = new List<string>();

            // first files from root directory then from subdirectories
            foreach (var path in data)
            {
                //if (!Path.Exists(path))
                    //continue;

                if (Path.Exists(path) && IsDirectory(path))
                {
                    // gets all items from this directory and it's subdirectories
                    foreach (var file in GetFiles(Directory.GetFileSystemEntries(path)))
                        files.Add(file);
                }

                // if no directory just add files
                else
                    files.Add(path);

                
            }

            return files;
        }

        /// <summary>
        ///     Returns true if file in given path is a directory.
        /// </summary>
        private bool IsDirectory(string path)
        {
            return (File.GetAttributes(path) & FileAttributes.Directory) == FileAttributes.Directory;
        }

        #endregion
    }
}
