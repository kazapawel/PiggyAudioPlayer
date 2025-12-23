using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using System.Collections;

namespace PiggyAudioPlayer.Core.Commands.PlaylistCommands
{
    public class RemoveItemsCommand : CommandBase
    {
        private readonly PlaylistViewModel _playlistViewModel;

        public RemoveItemsCommand(PlaylistViewModel playlistViewModel)
        {
            _playlistViewModel = playlistViewModel;
        }

        public override void Execute(object parameter)
        {
            if (parameter is not IList selectedItems)
                return;

            var itemsToRemove = selectedItems
                .OfType<PlaylistItemViewModel>()
                .ToList();

            foreach (var item in itemsToRemove)
                _playlistViewModel.PlaylistItems.Remove(item);
        }
    }
}
