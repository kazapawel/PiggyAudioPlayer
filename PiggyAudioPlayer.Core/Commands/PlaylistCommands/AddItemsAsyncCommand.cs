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

                var allFiles = await Task.Run(() => _fileEnumerator.GetAllFilesPaths(paths));

                var supportedFiles = allFiles
                    .Where(x => _extensionProvider.SupportedFileExtensions.Contains(Path.GetExtension(x)));

                if (supportedFiles is null || !supportedFiles.Any())
                    return;

                var audioFiles = await _metadataRepository.GetAudioFilesMetadataByPathsAsync(supportedFiles);

                foreach (var item in audioFiles)
                    _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(item));

                // TO DO: test in future how adding files one by one works
                //Dispatcher.Invoke(() =>
                //      _playlistViewModel.PlaylistItems.Add(...)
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
    }
}
