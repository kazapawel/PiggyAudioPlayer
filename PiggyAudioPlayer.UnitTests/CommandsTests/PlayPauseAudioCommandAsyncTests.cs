using Moq;
using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.AudioPlayerCommands;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.UnitTests.CommandsTests
{
    public class PlayPauseAudioCommandAsyncTests
    {
        [Fact]
        public async Task ExecuteAsync_WhenAudioIsPlaying_ShouldChangeStateToPause()
        {
            // arrange
            var audioPlayerService = new Mock<IAudioPlayerService>();
            var eventService = new Mock<AudioPlayerEventService>();
            
            var audioPathProvider = new Mock<IAudioPathProvider>();
            audioPathProvider.SetupProperty(x => x.LoadedAudioPath, "default_path");

            var audioPlaybackState = new Mock<IAudioPlaybackState>();
            audioPlaybackState.SetupProperty(x => x.AudioPlayerState, AudioPlayerState.Playing);

            var command = new PlayPauseAudioCommandAsync(
                audioPlaybackState: audioPlaybackState.Object,
                audioPlayerService: audioPlayerService.Object,
                audioProvider: audioPathProvider.Object,
                eventService: eventService.Object
            );

            // act
            await command.ExecuteAsync(null);

            // assert
            Assert.Equal(AudioPlayerState.Paused, audioPlaybackState.Object.AudioPlayerState);
        }

        [Fact]
        public async Task ExecuteAsync_WhenAudioIsPaused_ShouldChangeStateToPlaying()
        {
            // arrange
            var audioPlayerService = new Mock<IAudioPlayerService>();
            var eventService = new Mock<AudioPlayerEventService>();
            
            var audioPathProvider = new Mock<IAudioPathProvider>();
            audioPathProvider.SetupProperty(x => x.LoadedAudioPath, "default_path");

            var audioPlaybackState = new Mock<IAudioPlaybackState>();
            audioPlaybackState.SetupProperty(x => x.AudioPlayerState, AudioPlayerState.Paused);

            var command = new PlayPauseAudioCommandAsync(
                audioPlaybackState: audioPlaybackState.Object,
                audioPlayerService: audioPlayerService.Object,
                audioProvider: audioPathProvider.Object,
                eventService: eventService.Object
            );

            // act
            await command.ExecuteAsync(null);

            // assert
            Assert.Equal(AudioPlayerState.Playing, audioPlaybackState.Object.AudioPlayerState);
        }

        [Fact]
        public async Task ExecuteAsync_WhenAudioIsStopped_ShouldChangeStateToPlaying()
        {
            // arrange
            var audioPlayerService = new Mock<IAudioPlayerService>();
            var eventService = new Mock<AudioPlayerEventService>();

            var audioPathProvider = new Mock<IAudioPathProvider>();
            audioPathProvider.SetupProperty(x => x.LoadedAudioPath, "default_path");
            
            var audioPlaybackState = new Mock<IAudioPlaybackState>();
            audioPlaybackState.SetupProperty(x => x.AudioPlayerState, AudioPlayerState.Stopped);

            var command = new PlayPauseAudioCommandAsync(
                audioPlaybackState: audioPlaybackState.Object,
                audioPlayerService: audioPlayerService.Object,
                audioProvider: audioPathProvider.Object,
                eventService: eventService.Object
            );

            // act
            await command.ExecuteAsync(null);

            // assert
            Assert.Equal(AudioPlayerState.Playing, audioPlaybackState.Object.AudioPlayerState);
        }
    }
}
