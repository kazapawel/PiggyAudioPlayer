using Moq;
using PiggyAudioPlayer.Core.Commands.AudioPlayerCommands;
using PiggyAudioPlayer.Core.Commands.Interfaces;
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
            var audioPlaybackState = new Mock<IAudioPlaybackState>();
            audioPlaybackState.SetupProperty(x => x.AudioPlayerState, AudioPlayerState.Playing);

            var command = new StopAudioCommand(
                audioPlaybackState: audioPlaybackState.Object,
                audioPlayerService: audioPlayerService.Object,
                eventService: eventService.Object
            );

            // act
            command.Execute();

            // assert
            Assert.Equal(AudioPlayerState.Stopped, audioPlaybackState.Object.AudioPlayerState);
        }

        [Fact]
        public void Execute_WhenAudioIsPaused_ShouldSetStateToStopped()
        {
            // arrange
            var audioPlayerService = new Mock<IAudioPlayerService>();
            var eventService = new Mock<AudioPlayerEventService>();
            var audioPlaybackState = new Mock<IAudioPlaybackState>();
            audioPlaybackState.SetupProperty(x => x.AudioPlayerState, AudioPlayerState.Paused);

            var command = new StopAudioCommand(
                audioPlaybackState: audioPlaybackState.Object,
                audioPlayerService: audioPlayerService.Object,
                eventService: eventService.Object
            );

            // act
            command.Execute();

            // assert
            Assert.Equal(AudioPlayerState.Stopped, audioPlaybackState.Object.AudioPlayerState);
        }

        [Fact]
        public void Execute_WhenAudioIsStopped_ShouldDoNothing()
        {
            // arrange
            var audioPlayerService = new Mock<IAudioPlayerService>();
            var eventService = new Mock<AudioPlayerEventService>();
            var audioPlaybackState = new Mock<IAudioPlaybackState>();
            audioPlaybackState.SetupProperty(x => x.AudioPlayerState, AudioPlayerState.Stopped);

            var command = new StopAudioCommand(
                audioPlaybackState: audioPlaybackState.Object,
                audioPlayerService: audioPlayerService.Object,
                eventService: eventService.Object
            );

            // act
            command.Execute();

            // assert
            Assert.Equal(AudioPlayerState.Stopped, audioPlaybackState.Object.AudioPlayerState);
        }
    }
}
