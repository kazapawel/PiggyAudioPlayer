using Moq;
using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.PlaylistCommands;
using PiggyAudioPlayer.Core.Models;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using System.Collections.ObjectModel;
using System.IO;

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
            {
                new [] { "file_1.wav", "file_2.mp3"},
                new [] {".aiff" },
                0
            },
        };

        [Fact]
        public async Task Execute_WhenParameterIsNotIEnumerableString_DoesNothing()
        {
            // arrange
            var audioFileService = new Mock<IAudioFileService>();

            var item1 = new PlaylistItemViewModel(new AudioFile("path1", "file1"));
            var item2 = new PlaylistItemViewModel(new AudioFile("path2", "file2"));
            var item3 = new PlaylistItemViewModel(new AudioFile("path3", "file3"));

            var playlistItems = new ObservableCollection<PlaylistItemViewModel> { item1, item2, item3 };
            var playlist = new Mock<IPlaylist<PlaylistItemViewModel>>();
            playlist.SetupProperty(x => x.PlaylistItems, playlistItems);

            var command = new AddItemsCommandAsync(
                playlistViewModel: playlist.Object,
                audioFileService: audioFileService.Object
            );

            var item4 = new PlaylistItemViewModel(new AudioFile("path4", "file4"));
            var item5 = new PlaylistItemViewModel(new AudioFile("path5", "file6"));
            var parameter = new Dictionary<long, PlaylistItemViewModel>
            {
                { 1, item4 },
                { 2, item5 }
            };

            // act
            await command.ExecuteAsync(parameter);

            // assert
            Assert.Equal(3, playlist.Object.PlaylistItems.Count);
            Assert.Contains(item1, playlist.Object.PlaylistItems);
            Assert.Contains(item2, playlist.Object.PlaylistItems);
            Assert.Contains(item3, playlist.Object.PlaylistItems);
            Assert.DoesNotContain(item4, playlist.Object.PlaylistItems);
            Assert.DoesNotContain(item5, playlist.Object.PlaylistItems);
        }

        [Theory]
        [MemberData(nameof(Input))]
        public async Task Execute_WhenFilesHaveSupportedExtensions_ShouldAddItemsToPlaylist(
            string[] inputPaths,
            string[] supportedExtensions,
            int totalCount
        )
        {
            // arrange
            var audioFileService = new Mock<IAudioFileService>();

            audioFileService.Setup(x => x.GetAudioFiles(It.IsAny<IEnumerable<string>>()))
                .Returns((IEnumerable<string> paths) => paths
                    .Select(path => supportedExtensions.Contains(Path.GetExtension(path))
                        ? AudioFileResult.Success(new AudioFile(
                            Path: path,
                            FileName: path
                        ))
                        : AudioFileResult.Failure(
                            data: new AudioFile(
                                Path: path,
                                FileName: Path.GetFileName(path)
                            ),
                            context: new AudioFileResult.AudioFileFailureContext(
                                Reason: AudioFileResult.AudioFileMetadataFailureReason.FileTypeNotSupported,
                                Error: "File type not supported.")
                        )
                        ).ToList());

            var playlistViewModel = new Mock<IPlaylist<PlaylistItemViewModel>>();
            var playlistItems = new ObservableCollection<PlaylistItemViewModel>();
            playlistViewModel.SetupProperty(x => x.PlaylistItems, playlistItems);

            var command = new AddItemsCommandAsync(
                playlistViewModel: playlistViewModel.Object,
                audioFileService: audioFileService.Object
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
