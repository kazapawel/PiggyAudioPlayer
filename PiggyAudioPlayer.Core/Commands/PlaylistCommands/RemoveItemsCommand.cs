using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;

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
            var selectedItems = (System.Collections.IList)parameter;

            var itemsToRemove = selectedItems.Cast<PlaylistItemViewModel>();

            foreach (var item in itemsToRemove.ToList())
                _playlistViewModel.PlaylistItems.Remove(item);
        }
    }
}
