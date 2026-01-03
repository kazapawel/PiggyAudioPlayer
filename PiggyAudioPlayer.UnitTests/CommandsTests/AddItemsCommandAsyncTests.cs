using Moq;
using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.PlaylistCommands;
using PiggyAudioPlayer.Core.Models.AudioFileMetadata;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Infrastructure;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiggyAudioPlayer.UnitTests.CommandsTests
{
    public class AddItemsCommandAsyncTests
    {
        public static TheoryData<string[], string[], int> Input => new()
        {
            {
                new [] { "file_1.wav", "file_2.mp3", "file_3.mp4", "file_4.not_supported" },
                new [] {".mp3", ".wav", ".aiff" },
                2
            },
            {
                new [] { "file_1.wav", "file_4.not_supported" },
                new [] {".mp3", ".wav", ".aiff" },
                1
            },
        };
        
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
            var playlist = new Mock<IPlaylist<PlaylistItemViewModel>>();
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

        
        public async Task Execute_WhenCorrectPathsAreAdded_ShouldAddItemsToPlaylist2(string[] inputPaths)
        {
            var extensionProvider = new Mock<ISupportedFileExtensionProvider>();
            extensionProvider.Setup(x => x.SupportedFileExtensions).Returns([".mp3", ".wav", ".aiff"]);

            var fileEnumerator = new Mock<IFileEnumerator>();
            fileEnumerator
                .Setup(x => x.GetAllFilesPaths(It.IsAny<string[]>()))
                .Returns((string[] paths) => paths);

            var metadataRepository = new Mock<IAudioFileMetadataRepository>();
            metadataRepository
                .Setup(x => x.GetAudioFilesMetadataByPathsAsync(It.IsAny<IEnumerable<string>>()))
                .ReturnsAsync((IEnumerable<string> paths) => paths.Select(path => new AudioFileMetadata(path, "file_name"))
                .ToList());

            var playlist = new Mock<IPlaylist<PlaylistItemViewModel>>();
            var playlistItems = new ObservableCollection<PlaylistItemViewModel>();
            playlist.SetupProperty(x => x.PlaylistItems, playlistItems);

            var command = new AddItemsAsyncCommand(
                 playlistViewModel: playlist.Object,
                 metadataRepository: metadataRepository.Object,
                 fileEnumerator: fileEnumerator.Object,
                 extensionProvider: extensionProvider.Object
             );

            // act
            await command.ExecuteAsync(inputPaths);

            // assert
            Assert.Contains(playlist.Object.PlaylistItems, x => x.Path == "file_1.wav");
        }

        [Theory]
        [MemberData(nameof(Input))]
        public async Task Execute_WhenCorrectPathsAreAdded_ShouldAddItemsToPlaylist(
            string[] inputPaths,
            string[] supportedExtensions,
            int totalCount
        )
        {
            // arrange
            var fileEnumerator = new Mock<IFileEnumerator>();
            fileEnumerator.Setup(x => x.GetAllFilesPaths(It.IsAny<IEnumerable<string>>())).Returns(inputPaths);
            
            var extensionProvider = new Mock<ISupportedFileExtensionProvider>();
            extensionProvider.Setup(x => x.SupportedFileExtensions).Returns(supportedExtensions);

            var metadataRepository = new Mock<IAudioFileMetadataRepository>();
            metadataRepository.Setup(x => x.GetAudioFilesMetadataByPathsAsync(It.IsAny<IEnumerable<string>>()))
                .ReturnsAsync((IEnumerable<string> paths) => paths.Select(p => new AudioFileMetadata(path: p, fileName: "ech")).ToList());

            var playlistViewModel = new Mock<IPlaylist<PlaylistItemViewModel>>();
            var playlistItems = new ObservableCollection<PlaylistItemViewModel>();
            playlistViewModel.SetupProperty(x => x.PlaylistItems, playlistItems);

            var command = new AddItemsAsyncCommand(
                playlistViewModel: playlistViewModel.Object,
                metadataRepository: metadataRepository.Object,
                fileEnumerator: fileEnumerator.Object,
                extensionProvider: extensionProvider.Object
            );

            // act
            await command.ExecuteAsync(inputPaths);

            // assert
            Assert.Equal(totalCount, playlistViewModel.Object.PlaylistItems.Count);

            var addedExtensions = playlistViewModel.Object.PlaylistItems.Select(item => Path.GetExtension(item.Path));
            Assert.All(addedExtensions, extension => Assert.Contains(extension, supportedExtensions));
        }
    }
}
