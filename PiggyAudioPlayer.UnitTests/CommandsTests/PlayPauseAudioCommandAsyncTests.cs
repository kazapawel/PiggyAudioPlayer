using Moq;
using PiggyAudioPlayer.Core.Commands.AudioPlayerCommands;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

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
            var audioProviderStore = new Mock<AudioProviderStore>();
            var eventService = new Mock<AudioPlayerEventService>();

            //audioProviderStore.SetupAllProperties();
            //audioProviderStore.SetupSet(x => x.LoadedAudioPath = "default");
            //audioProviderStore.Setup(x => x.LoadedAudioPath).Returns("not empty");
            audioProviderStore.SetupProperty(x => x.LoadedAudioPath, "default");

            var audioPlayerViewModel = new AudioPlayerViewModel(
                audioPlayerService: audioPlayerService.Object,
                audioPlayerSettingsProvider: audioPlayerSettingsProvider.Object,
                audioProvider: audioProviderStore.Object,
                eventService: eventService.Object
            )
            {
                AudioPlayerState = AudioPlayerState.Playing
            };


            var command = new PlayPauseAudioCommandAsync(
                audioPlayerViewModel: audioPlayerViewModel,
                audioPlayerService: audioPlayerService.Object,
                audioProvider: audioProviderStore.Object,
                eventService: eventService.Object
            );

            // act
            command.Execute(null);

            // assert
            Assert.Equal(AudioPlayerState.Paused, audioPlayerViewModel.AudioPlayerState);

            }
    }
}
