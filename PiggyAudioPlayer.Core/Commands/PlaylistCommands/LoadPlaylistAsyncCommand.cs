using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class LoadPlaylistAsyncCommand : CommandBaseAsync
    {
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly IPlaylistRepository _playlistRepository;
        private readonly IAudioFileMetadataService _metadataService;
        private readonly IPlaylistSettingsProvider _playlistSettings;
        private readonly IFileEnumerator _fileEnumerator;

        public LoadPlaylistAsyncCommand(
            PlaylistViewModel viewModel,
            IPlaylistRepository playlistRepository,
            IAudioFileMetadataService metadataService,
            IFileEnumerator fileEnumerator,
            IPlaylistSettingsProvider playlistSettings
        )
        {
            _playlistViewModel = viewModel;
            _playlistRepository = playlistRepository;
            _metadataService = metadataService;
            _fileEnumerator = fileEnumerator;
            _playlistSettings = playlistSettings;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            try
            {
                //_playlistViewModel.IsBusy = true;

                //if (string.IsNullOrWhiteSpace(_playlistSettings.PlaylistPath)
                //    || !File.Exists(_playlistSettings.PlaylistPath))
                //{
                //    _playlistSettings.PlaylistPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "default_piggy_playlist.txt");
                //    return;
                //}

                //var playlist = await _playlistRepository.GetPlaylistByPathAsync(_playlistSettings.PlaylistPath);

                //var allFiles = _fileEnumerator.GetAllFilesPaths(playlist.Items);
                ////var audioFiles = await _metadataService.GetAudioFilesMetadataAsync(playlist.Items);

                //var audioFiles = await Task.Run(() => _metadataService.GetAudioFilesMetadata(playlist.Items));

                //foreach (var item in audioFiles)
                //{
                //    var itemViewModel = item.IsSuccess
                //        ? new PlaylistItemViewModel(item.Data)
                //        : new PlaylistItemViewModel(
                //            path: "err "//item.Data.Path
                //        );

                //    _playlistViewModel.PlaylistItems.Add(itemViewModel);
                //}
            }
            catch (Exception)
            {
                // TO DO: error service
                throw;
            }
            finally
            {
                _playlistViewModel.IsBusy = false;
            }
        }
    }
}
