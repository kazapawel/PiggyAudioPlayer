using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.Models.Playlist;
using PiggyAudioPlayer.Desktop.Wpf.UserSettings;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands.PlaylistCommands
{
    public class SavePlaylistCommand : CommandBase
    {
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly IPlaylistRepository _playlistRepository;
        private readonly UserSettingsService _userSettingsService;

        public SavePlaylistCommand(
            PlaylistViewModel playlistViewModel,
            IPlaylistRepository playlistRepository,
            UserSettingsService userSettingsService
        )
        {
            _playlistViewModel = playlistViewModel;
            _playlistRepository = playlistRepository;
            _userSettingsService = userSettingsService;
        }

        public override void Execute(object parameter)
        {
            _playlistRepository.SavePlaylistAsync(new Playlist
            {
                Path = _userSettingsService.PlaylistPath,
                Name = "my playlist",
                Items = _playlistViewModel.PlaylistItems.Select(item => item.Path).ToArray(),
            });
        }
    }
}
