using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using static PiggyAudioPlayer.Core.Models.AudioFileResult;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class LoadPlaylistAsyncCommand : CommandBaseAsync
    {
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly IPlaylistRepository _playlistRepository;
        private readonly IAudioFileService _audioFileService;
        private readonly IPlaylistSettingsProvider _playlistSettings;

        public LoadPlaylistAsyncCommand(
            PlaylistViewModel viewModel,
            IPlaylistRepository playlistRepository,
            IAudioFileService audioFileService,
            IPlaylistSettingsProvider playlistSettings
        )
        {
            _playlistViewModel = viewModel;
            _playlistRepository = playlistRepository;
            _audioFileService = audioFileService;
            _playlistSettings = playlistSettings;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            try
            {
                _playlistViewModel.IsBusy = true;

                if (string.IsNullOrWhiteSpace(_playlistSettings.PlaylistPath)
                    || !File.Exists(_playlistSettings.PlaylistPath)
                )
                {
                    _playlistSettings.PlaylistPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "default_piggy_playlist.txt");
                    return;
                }

                var playlist = await _playlistRepository.GetPlaylistByPathAsync(_playlistSettings.PlaylistPath);

                var results = await Task.Run(() => _audioFileService.GetAudioFiles(playlist.Items));
                
                foreach (var item in results)
                {
                    if (item.IsSuccess)
                    {
                        _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(item.Data));
                    }
                    else
                    {
                        if (item.FailureContext.Reason != AudioFileMetadataFailureReason.FileTypeNotSupported)
                        {
                            _playlistViewModel.PlaylistItems.Add(new PlaylistItemViewModel(
                                item.Data,
                                isCorrupted: true,
                                item.FailureContext.Error
                            ));
                        }
                    }
                }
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
