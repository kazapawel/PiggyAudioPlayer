using Moq;
using PiggyAudioPlayer.Core.Commands.AudioPlayerCommands;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiggyAudioPlayer.UnitTests
{
    public class SrtopAudioCommandTests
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
            );

            viewModel.AudioPlayerState = AudioPlayerState.Playing;

            var command = new StopAudioCommand(
                viewModel, 
                audioPlayerService.Object,
                eventService.Object
            );

            // act
            command.Execute();

            // assert
            Assert.Equal(AudioPlayerState.Stopped, viewModel.AudioPlayerState);
        }
    }
}
