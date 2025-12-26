using Moq;
using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.PlaylistCommands;
using PiggyAudioPlayer.Core.Models.AudioFileMetadata;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Infrastructure;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiggyAudioPlayer.UnitTests.CommandsTests
{
    public class AddItemsCommandAsyncTests
    {
        [Fact]   
        public async Task Execute_WhenParameterIsNotIEnumerableString_DoesNothing()
        {
            // arrange
            var repository = new Mock<IAudioFileMetadataRepository>();
            var fileEnumerator = new Mock<IFileEnumerator>();
            var extensionProvider = new Mock<ISupportedFileExtensionProvider>();

            var item1 = new PlaylistItemViewModel(new AudioFileMetadata("path1", "file1"));
            var item2 = new PlaylistItemViewModel(new AudioFileMetadata("path2", "file2"));
            var item3 = new PlaylistItemViewModel(new AudioFileMetadata("path3", "file3"));

            var playlistItems = new ObservableCollection<PlaylistItemViewModel> { item1, item2, item3 };
            var playlist  = new Mock<IPlaylist<PlaylistItemViewModel>>();
            playlist.SetupProperty(x => x.PlaylistItems, playlistItems);
            
            var command = new AddItemsAsyncCommand(
                playlistViewModel: playlist.Object,
                metadataRepository: repository.Object,
                fileEnumerator: fileEnumerator.Object,
                extensionProvider: extensionProvider.Object
            );

            var parameter = new Dictionary<string, string> { { "one", "one" } };
            
            // act
            await command.ExecuteAsync(parameter);

            // assert
            Assert.Equal(3, playlist.Object.PlaylistItems.Count);
            Assert.Contains(item1, playlist.Object.PlaylistItems);
            Assert.Contains(item2, playlist.Object.PlaylistItems);
            Assert.Contains(item3, playlist.Object.PlaylistItems);
        }

        public void Execute_WhenAddingFilesToPlaylist_ShouldChangeState()
        {

        }

        
        public async Task Execute_WhenCorrectPathsAreAdded_ShouldAddItemsToPlaylist()
        {
            var files = new string[] { "file_1.wav", "file_2.mp3", "file_3.mp4" };
            var playlist = new Mock<IPlaylist<PlaylistItemViewModel>>();

            var playlistItems = new ObservableCollection<PlaylistItemViewModel>();
            playlist.SetupProperty(x => x.PlaylistItems, playlistItems);

            var extensionProvider = new SupportedFileExtensionProvider();
            var repository = new Mock<IAudioFileMetadataRepository>();

            //var command = new AddItemsAsyncCommand(
            //     playlistViewModel: playlist.Object,
            //     metadataRepository: repository.Object,
            //     extensionProvider: extensionProvider
            // );

            //// act
            //await command.ExecuteAsync(files);

            // assert
            Assert.Contains(playlist.Object.PlaylistItems, x => x.Path == "file_1.wav");
            Assert.Contains(playlist.Object.PlaylistItems, x => x.Path == "file_2.wav");
            Assert.Contains(playlist.Object.PlaylistItems, x => x.Path == "file_3.wav");
        }
    }
}
