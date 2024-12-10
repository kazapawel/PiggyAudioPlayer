using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.Models.Playlist;
using PiggyAudioPlayer.Core.ViewModels;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class SavePlaylistAsyncCommand : CommandBaseAsync
    {
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly IPlaylistRepository _playlistRepository;
        //private readonly UserSettingsService _userSettingsService;

        public SavePlaylistAsyncCommand(
            PlaylistViewModel playlistViewModel,
            IPlaylistRepository playlistRepository
        //UserSettingsService userSettingsService
        )
        {
            _playlistViewModel = playlistViewModel;
            _playlistRepository = playlistRepository;
            //_userSettingsService = userSettingsService;
        }

        protected override async Task ExecuteAsync(object parameter)
        {
            await _playlistRepository.SavePlaylistAsync(new Playlist
            {
                Path = string.Empty,// _userSettingsService.PlaylistPath,
                Name = "my playlist", // from viewmodel
                Items = _playlistViewModel.PlaylistItems.Select(item => item.Path).ToArray(),
            });
        }
    }
}
