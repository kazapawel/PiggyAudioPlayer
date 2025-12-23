using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities.Serialization;
using Moq;
using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.PlaylistCommands;
using PiggyAudioPlayer.Core.Models.AudioFileMetadata;
using PiggyAudioPlayer.Core.ViewModels;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiggyAudioPlayer.UnitTests.CommandsTests
{
    public class RemoveItemsCommandTests
    {
        [Fact]
        public void Execute_NotIList_ShouldNotRemoveItems()
        {
            // arrange
            var item1 = new PlaylistItemViewModel(new AudioFileMetadata("path1", "file1"));
            var item2 = new PlaylistItemViewModel(new AudioFileMetadata("path2", "file2"));
            var item3 = new PlaylistItemViewModel(new AudioFileMetadata("path3", "file3"));

            var playlistItems = new ObservableCollection<PlaylistItemViewModel> { item1, item2, item3 };

            var viewModel = new Mock<IPlaylistItems<PlaylistItemViewModel>>();
            viewModel.SetupProperty(x => x.PlaylistItems, playlistItems);

            var command = new RemoveItemsCommand(viewModel.Object);

            var itemsToRemove = new Dictionary<int, PlaylistItemViewModel>
            {
                { 1, item1 },
                { 2, item2 },
                { 3, item3 },
            };

            // act
            command.Execute(itemsToRemove);

            // assert
            Assert.Contains(item1, viewModel.Object.PlaylistItems);
            Assert.Contains(item2, viewModel.Object.PlaylistItems);
            Assert.Contains(item3, viewModel.Object.PlaylistItems);
        }
        

        [Fact]
        public void Execute_RemoveAll_ShouldBeEmptyCollection()
        {
            // arrange
            var item1 = new PlaylistItemViewModel(new AudioFileMetadata("path1", "file1"));
            var item2 = new PlaylistItemViewModel(new AudioFileMetadata("path2", "file2"));
            var item3 = new PlaylistItemViewModel(new AudioFileMetadata("path3", "file3"));

            var playlistItems = new ObservableCollection<PlaylistItemViewModel> { item1, item2, item3 };
            
            var viewModel = new Mock<IPlaylistItems<PlaylistItemViewModel>>();
            viewModel.SetupProperty(x => x.PlaylistItems, playlistItems);

            var command = new RemoveItemsCommand(viewModel.Object);

            var itemsToRemove = new ObservableCollection<PlaylistItemViewModel> { item1, item2, item3 };

            // act
            command.Execute(itemsToRemove);

            // assert
            Assert.Empty(viewModel.Object.PlaylistItems);
        }

        
    }
}
