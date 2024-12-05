using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Models.AudioFileMetadata;
using PiggyAudioPlayer.Desktop.Wpf.Models.Playlist;
using PiggyAudioPlayer.Desktop.Wpf.UserSettings;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;
using System.IO;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
{
    public class LoadPlaylistAsyncCommand : CommandBaseAsync
    {
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly IPlaylistRepository _playlistRepository;
        private readonly IAudioFileMetadataRepository _metadataRepository;
        private readonly UserSettingsService _userSettingsService;

        public LoadPlaylistAsyncCommand(
            PlaylistViewModel viewModel,
            IPlaylistRepository playlistRepository,
            IAudioFileMetadataRepository metadataRepository,
            UserSettingsService userSettingsService
        )
        {
            _playlistViewModel = viewModel;
            _playlistRepository = playlistRepository;
            _metadataRepository = metadataRepository;
            _userSettingsService = userSettingsService;
        }

        protected override async Task ExecuteAsync(object parameter)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_userSettingsService.PlaylistPath))
                {
                    _userSettingsService.PlaylistPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "default piggy playlist.txt");
                    return;
                }

                var playlist = await _playlistRepository.GetPlaylistByPathAsync(_userSettingsService.PlaylistPath);
                var audioFiles = await _metadataRepository.GetAudioFilesMetadataByPathsAsync(playlist.Items);

                foreach (var item in audioFiles)
                    _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(item));
            }
            catch (Exception)
            {
                // TO DO: error service
                throw;
            }
        }
    }
}
