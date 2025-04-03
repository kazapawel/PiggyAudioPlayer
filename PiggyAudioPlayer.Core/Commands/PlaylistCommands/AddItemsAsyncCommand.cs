using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.Models.AudioFileMetadata;
using PiggyAudioPlayer.Core.ViewModels;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class AddItemsAsyncCommand : CommandBaseAsync
    {
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly IAudioFileMetadataRepository _metadataRepository;
        // in the future this will be elsewhere 
        private readonly string[] _extensions =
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
        public AddItemsAsyncCommand(
            PlaylistViewModel playlistViewModel,
            IAudioFileMetadataRepository metadataRepository
        )
        {
            _playlistViewModel = playlistViewModel;
            _metadataRepository = metadataRepository;
        }

        protected override async Task ExecuteAsync(object parameter)
        {

            try
            {
                var data = (IEnumerable<string>)parameter;
                //await AddItemsToPlaylistAsync(data);
                var files = await Task.Run(() => GetFiles(data));
                var incomingFiles = files.Where(x => _extensions.Contains(Path.GetExtension(x)));
                    
                //_playlistViewModel.IsBusy = true;
                
                if (incomingFiles is null || !incomingFiles.Any())
                        return;

                var audioFiles = await _metadataRepository.GetAudioFilesMetadataByPathsAsync(incomingFiles);
                
                foreach (var item in audioFiles)
                    _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(item));

            }
            catch (Exception)
            {

                throw;
            }

            
        }

        private async Task AddItemsToPlaylistAsync(IEnumerable<string> files)
        {
            var paths = await Task.Run(() => GetFiles(files));
            //AddItemsToPlaylist(data);
        }

        private void AddItemsToPlaylist(IEnumerable<string> files)
        {
            //return files.Where(x => _extensions.Contains(Path.GetExtension(x)));
        }

        #region FileHelpers

        /// <summary>
        ///     Gets all files paths from parent directory and all subdirectories.
        /// </summary>
        private List<string> GetFiles(IEnumerable<string> data)
        {
            var files = new List<string>();

            // first files from root directory then from subdirectories
            foreach (var path in data.OrderBy(x => IsDirectory(x)))
            {
                if (IsDirectory(path))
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


        // old:
        //try
        //{
        //    _playlistViewModel.IsBusy = true;

        //    if (_playlistViewModel.IncomingFilesPaths is null || !_playlistViewModel.IncomingFilesPaths.Any())
        //        return;

        //    var audioFiles = await _metadataRepository.GetAudioFilesMetadataByPathsAsync(_playlistViewModel.IncomingFilesPaths);

        //    foreach (var item in audioFiles)
        //        _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(item));
        //}
        //catch (Exception)
        //{
        //    // TO DO: error service
        //    throw;
        //}
        //finally
        //{
        //    _playlistViewModel.IsBusy = false;
        //}
    }
}
