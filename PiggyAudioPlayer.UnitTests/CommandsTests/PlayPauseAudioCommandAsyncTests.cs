using Moq;
using PiggyAudioPlayer.Core.Commands.AudioPlayerCommands;
using PiggyAudioPlayer.Core.Commands.Interfaces;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.UnitTests.CommandsTests
{
    public class PlayPauseAudioCommandAsyncTests
    {
        [Fact]
        public void ExecuteAsync_WhenAudioIsPlaying_ShouldChangeStateToPause()
        {
            // arrange
            var audioPlayerService = new Mock<IAudioPlayerService>();
            var audioProviderStore = new AudioProviderStore { LoadedAudioPath = "default" };
            var eventService = new Mock<AudioPlayerEventService>();

            var audioPlaybackState = new Mock<IAudioPlaybackState>();
            audioPlaybackState.SetupProperty(x => x.AudioPlayerState, AudioPlayerState.Playing);

            var command = new PlayPauseAudioCommandAsync(
                audioPlaybackState: audioPlaybackState.Object,
                audioPlayerService: audioPlayerService.Object,
                audioProvider: audioProviderStore,
                eventService: eventService.Object
            );

            // act
            command.Execute(null);

            // assert
            Assert.Equal(AudioPlayerState.Paused, audioPlaybackState.Object.AudioPlayerState);
        }

        [Fact]
        public void ExecuteAsync_WhenAudioIsPaused_ShouldChangeStateToPlaying()
        {
            // arrange
            var audioPlayerService = new Mock<IAudioPlayerService>();
            var audioProviderStore = new AudioProviderStore { LoadedAudioPath = "default" };
            var eventService = new Mock<AudioPlayerEventService>();
            var audioPlaybackState = new Mock<IAudioPlaybackState>();
            audioPlaybackState.SetupProperty(x => x.AudioPlayerState, AudioPlayerState.Paused);

            var command = new PlayPauseAudioCommandAsync(
                audioPlaybackState: audioPlaybackState.Object,
                audioPlayerService: audioPlayerService.Object,
                audioProvider: audioProviderStore,
                eventService: eventService.Object
            );

            // act
            command.Execute(null);

            // assert
            Assert.Equal(AudioPlayerState.Playing, audioPlaybackState.Object.AudioPlayerState);
        }

        [Fact]
        public void ExecuteAsync_WhenAudioIsStopped_ShouldChangeStateToPlaying()
        {
            // arrange
            var audioPlayerService = new Mock<IAudioPlayerService>();
            var audioProviderStore = new AudioProviderStore { LoadedAudioPath = "default" };
            var eventService = new Mock<AudioPlayerEventService>();
            var audioPlaybackState = new Mock<IAudioPlaybackState>();
            audioPlaybackState.SetupProperty(x => x.AudioPlayerState, AudioPlayerState.Stopped);

            var command = new PlayPauseAudioCommandAsync(
                audioPlaybackState: audioPlaybackState.Object,
                audioPlayerService: audioPlayerService.Object,
                audioProvider: audioProviderStore,
                eventService: eventService.Object
            );

            // act
            command.Execute(null);

            // assert
            Assert.Equal(AudioPlayerState.Playing, audioPlaybackState.Object.AudioPlayerState);
        }
    }
}
