using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using System.Collections;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class RemoveItemsCommand : CommandBase
    {
        private readonly IPlaylist<PlaylistItemViewModel> _playlist;

        public RemoveItemsCommand(IPlaylist<PlaylistItemViewModel> playlistViewModel)
        {
            _playlist = playlistViewModel;
        }

        public override void Execute(object parameter)
        {
            if (parameter is not IList selectedItems)
                return;

            var itemsToRemove = selectedItems
                .OfType<PlaylistItemViewModel>()
                .ToList();

            foreach (var item in itemsToRemove)
                _playlist.PlaylistItems.Remove(item);
        }
    }
}
