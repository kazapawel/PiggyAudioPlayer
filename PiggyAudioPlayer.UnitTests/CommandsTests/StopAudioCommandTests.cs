using Moq;
using PiggyAudioPlayer.Core.Commands.AudioPlayerCommands;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.UnitTests.CommandsTests
{
    public class StopAudioCommandTests
    {
        [Fact]
        public void Execute_WhenAudioIsPlaying_ShouldSetStateToStopped()
        {
            // arrange
            var audioPlayerService = new Mock<IAudioPlayerService>();
            var eventService = new Mock<AudioPlayerEventService>();

            var viewModel = new AudioPlayerViewModel(
                audioPlayerService.Object,
                new Mock<IAudioPlayerSettingsProvider>().Object,
                new Mock<AudioProviderStore>().Object,
                eventService.Object
            )
            {
                AudioPlayerState = AudioPlayerState.Playing
            };

            var command = new StopAudioCommand(
                viewModel,
                audioPlayerService.Object,
                eventService.Object
            );

            // act
            command.Execute();

            // assert
            audioPlayerService.Verify(x => x.StopAudio(), Times.Once);
            Assert.Equal(AudioPlayerState.Stopped, viewModel.AudioPlayerState);
        }

        [Fact]
        public void Execute_WhenAudioIsPaused_ShouldSetStateToStopped()
        {
            // arrange
            var audioPlayerService = new Mock<IAudioPlayerService>();
            var eventService = new Mock<AudioPlayerEventService>();

            var viewModel = new AudioPlayerViewModel(
                audioPlayerService.Object,
                new Mock<IAudioPlayerSettingsProvider>().Object,
                new Mock<AudioProviderStore>().Object,
                eventService.Object
            )
            {
                AudioPlayerState = AudioPlayerState.Paused
            };

            var command = new StopAudioCommand(
                viewModel,
                audioPlayerService.Object,
                eventService.Object
            );

            // act
            command.Execute();

            // assert
            audioPlayerService.Verify(x => x.StopAudio(), Times.Once);
            Assert.Equal(AudioPlayerState.Stopped, viewModel.AudioPlayerState);
        }

        [Fact]
        public void Execute_WhenAudioIsStopped_ShouldDoNothing()
        {
            // arrange
            var audioPlayerService = new Mock<IAudioPlayerService>();
            var eventService = new Mock<AudioPlayerEventService>();

            var viewModel = new AudioPlayerViewModel(
                audioPlayerService.Object,
                new Mock<IAudioPlayerSettingsProvider>().Object,
                new Mock<AudioProviderStore>().Object,
                eventService.Object
            )
            {
                AudioPlayerState = AudioPlayerState.Stopped
            };

            var command = new StopAudioCommand(
                viewModel,
                audioPlayerService.Object,
                eventService.Object
            );

            // act
            command.Execute();

            // assert
            audioPlayerService.Verify(x => x.StopAudio(), Times.Never);
            Assert.Equal(AudioPlayerState.Stopped, viewModel.AudioPlayerState);
        }
    }
}
