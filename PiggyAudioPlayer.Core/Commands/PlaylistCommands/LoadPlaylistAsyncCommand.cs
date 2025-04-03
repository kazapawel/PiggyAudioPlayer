using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.Models.AudioFileMetadata;
using PiggyAudioPlayer.Core.Models.Playlist;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class LoadPlaylistAsyncCommand : CommandBaseAsync
    {
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly IPlaylistRepository _playlistRepository;
        private readonly IAudioFileMetadataRepository _metadataRepository;
        private readonly IPlaylistSettingsProvider _playlistSettings;

        public LoadPlaylistAsyncCommand(
            PlaylistViewModel viewModel,
            IPlaylistRepository playlistRepository,
            IAudioFileMetadataRepository metadataRepository,
            IPlaylistSettingsProvider playlistSettings
        )
        {
            _playlistViewModel = viewModel;
            _playlistRepository = playlistRepository;
            _metadataRepository = metadataRepository;
            _playlistSettings = playlistSettings;
        }

        protected override async Task ExecuteAsync(object parameter)
        {
            try
            {
                _playlistViewModel.IsBusy = true;

                if (string.IsNullOrWhiteSpace(_playlistSettings.PlaylistPath)
                    || !File.Exists(_playlistSettings.PlaylistPath))
                {
                    _playlistSettings.PlaylistPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "default_piggy_playlist.txt");
                    return;
                }

                var playlist = await _playlistRepository.GetPlaylistByPathAsync(_playlistSettings.PlaylistPath);
                var audioFiles = await _metadataRepository.GetAudioFilesMetadataByPathsAsync(playlist.Items);

                foreach (var item in audioFiles)
                    _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(item));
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
