using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class AddItemsAsyncCommand : CommandBaseAsync
    {
        private readonly IPlaylist<PlaylistItemViewModel> _playlistViewModel;
        private readonly IAudioFileMetadataService _metadataRepository;
        private readonly IFileEnumerator _fileEnumerator;

        public AddItemsAsyncCommand(
            IPlaylist<PlaylistItemViewModel> playlistViewModel,
            IAudioFileMetadataService metadataRepository,
            IFileEnumerator fileEnumerator
        )
        {
            _playlistViewModel = playlistViewModel;
            _metadataRepository = metadataRepository;
            _fileEnumerator = fileEnumerator;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            try
            {
                if (parameter is not IEnumerable<string> paths)
                    return;

                _playlistViewModel.IsBusy = true;

                //var allFiles = await Task.Run(() => _fileEnumerator.GetAllFilesPaths(paths));
                //var allFiles = _fileEnumerator.GetAllFilesPaths(paths);
                var supportedFiles = await _fileEnumerator.GetSupportedFilesAsync(paths);
                
                if (supportedFiles is null || supportedFiles.Length == 0)
                    return;

                // TO DO:
                //var results = await _metadataRepository.GetAudioFilesMetadataAsync(supportedFiles);
                //var results = await Task.Run(() => _metadataRepository.GetAudioFilesMetadata(supportedFiles));

                //foreach (var item in results)
                //{
                //    _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(item.Data));

                //}
                //var empt3 = results.Where(item => string.IsNullOrWhiteSpace(item.Data.Path)).ToArray();
                //foreach (var item in results)
                //{
                //    var itemViewModel = item.IsSuccess
                //        ? new PlaylistItemViewModel(item.Data)
                //        : new PlaylistItemViewModel(
                //            path: item.Data.Path
                //        );

                //    _playlistViewModel.PlaylistItems.Add(itemViewModel);
                //}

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
