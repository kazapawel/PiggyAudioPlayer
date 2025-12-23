using Moq;
using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.PlaylistCommands;
using PiggyAudioPlayer.Core.Models.AudioFileMetadata;
using PiggyAudioPlayer.Core.ViewModels;
using System.Collections.ObjectModel;

namespace PiggyAudioPlayer.UnitTests.CommandsTests
{
    public class ClearPlaylistCommandTests
    {
        [Fact]
        public void Execute_WhenPlaylistHasItems_RemovesThemFromPlaylist()
        {
            // arrange
            var item1 = new PlaylistItemViewModel(new AudioFileMetadata("path1", "file1"));
            var item2 = new PlaylistItemViewModel(new AudioFileMetadata("path2", "file2"));
            var item3 = new PlaylistItemViewModel(new AudioFileMetadata("path3", "file3"));

            var playlistItems = new ObservableCollection<PlaylistItemViewModel> { item1, item2, item3 };

            var viewModel = new Mock<IPlaylistItems<PlaylistItemViewModel>>();
            viewModel.SetupProperty(x => x.PlaylistItems, playlistItems);

            var command = new ClearPlaylistCommand(viewModel.Object);

            // act
            command.Execute(null);

            // assert
            Assert.Empty(viewModel.Object.PlaylistItems);
        }

        [Fact]
        public void Execute_WhenPlaylistIsEmpty_DoesNothing()
        {
            // arrange
            var playlistItems = new ObservableCollection<PlaylistItemViewModel>();

            var viewModel = new Mock<IPlaylistItems<PlaylistItemViewModel>>();
            viewModel.SetupProperty(x => x.PlaylistItems, playlistItems);

            var command = new ClearPlaylistCommand(viewModel.Object);

            // act
            command.Execute(null);

            // assert
            Assert.Empty(viewModel.Object.PlaylistItems);
        }
    }
}
