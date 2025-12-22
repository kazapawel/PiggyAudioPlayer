using Moq;
using PiggyAudioPlayer.Core.Commands.AudioPlayerCommands;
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
            var audioPlayerSettingsProvider = new Mock<IAudioPlayerSettingsProvider>();
            var audioProviderStore = new AudioProviderStore { LoadedAudioPath = "default"};
            var eventService = new Mock<AudioPlayerEventService>();

            var audioPlayerViewModel = new AudioPlayerViewModel(
                audioPlayerService: audioPlayerService.Object,
                audioPlayerSettingsProvider: audioPlayerSettingsProvider.Object,
                audioProvider: audioProviderStore,
                eventService: eventService.Object
            )
            {
                AudioPlayerState = AudioPlayerState.Playing
            };


            var command = new PlayPauseAudioCommandAsync(
                audioPlayerViewModel: audioPlayerViewModel,
                audioPlayerService: audioPlayerService.Object,
                audioProvider: audioProviderStore,
                eventService: eventService.Object
            );

            // act
            command.Execute(null);

            // assert
            Assert.Equal(AudioPlayerState.Paused, audioPlayerViewModel.AudioPlayerState);

            }

        [Fact]
        public void ExecuteAsync_WhenAudioIsPaused_ShouldChangeStateToPlaying()
        {
            // arrange
            var audioPlayerService = new Mock<IAudioPlayerService>();
            var audioPlayerSettingsProvider = new Mock<IAudioPlayerSettingsProvider>();
            var audioProviderStore = new AudioProviderStore { LoadedAudioPath = "default" };
            var eventService = new Mock<AudioPlayerEventService>();

            var audioPlayerViewModel = new AudioPlayerViewModel(
                audioPlayerService: audioPlayerService.Object,
                audioPlayerSettingsProvider: audioPlayerSettingsProvider.Object,
                audioProvider: audioProviderStore,
                eventService: eventService.Object
            )
            {
                AudioPlayerState = AudioPlayerState.Paused
            };

            var command = new PlayPauseAudioCommandAsync(
                audioPlayerViewModel: audioPlayerViewModel,
                audioPlayerService: audioPlayerService.Object,
                audioProvider: audioProviderStore,
                eventService: eventService.Object
            );

            // act
            command.Execute(null);

            // assert
            Assert.Equal(AudioPlayerState.Playing, audioPlayerViewModel.AudioPlayerState);
        }

        [Fact]
        public void ExecuteAsync_WhenAudioIsStopped_ShouldChangeStateToPlaying()
        {
            // arrange
            var audioPlayerService = new Mock<IAudioPlayerService>();
            var audioPlayerSettingsProvider = new Mock<IAudioPlayerSettingsProvider>();
            var audioProviderStore = new AudioProviderStore { LoadedAudioPath = "default" };
            var eventService = new Mock<AudioPlayerEventService>();

            var audioPlayerViewModel = new AudioPlayerViewModel(
                audioPlayerService: audioPlayerService.Object,
                audioPlayerSettingsProvider: audioPlayerSettingsProvider.Object,
                audioProvider: audioProviderStore,
                eventService: eventService.Object
            )
            {
                AudioPlayerState = AudioPlayerState.Stopped
            };

            var command = new PlayPauseAudioCommandAsync(
                audioPlayerViewModel: audioPlayerViewModel,
                audioPlayerService: audioPlayerService.Object,
                audioProvider: audioProviderStore,
                eventService: eventService.Object
            );

            // act
            command.Execute(null);

            // assert
            Assert.Equal(AudioPlayerState.Playing, audioPlayerViewModel.AudioPlayerState);
        }
    }
}
