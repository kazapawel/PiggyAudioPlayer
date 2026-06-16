using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.Models;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class SavePlaylistCommand : CommandBase
    {
        private readonly PlaylistViewModel _playlistViewModel;
        private readonly IPlaylistRepository _playlistRepository;
        private readonly IPlaylistSettingsProvider _playlistSettings;

        public SavePlaylistCommand(
            PlaylistViewModel playlistViewModel,
            IPlaylistRepository playlistRepository,
            IPlaylistSettingsProvider playlistSettings
        )
        {
            _playlistViewModel = playlistViewModel;
            _playlistRepository = playlistRepository;
            _playlistSettings = playlistSettings;
        }

        public override void Execute(object parameter)
        {
            _playlistRepository.SavePlaylist(new Playlist
            {
                Path = _playlistSettings.PlaylistPath,
                Name = "my playlist", // TO DO: get from settings viewmodel via store
                Items = _playlistViewModel.PlaylistItems.Select(item => item.Path).ToArray(),
            });
        }
    }
}
