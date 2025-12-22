using Moq;
using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.AudioPlayerCommands;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.UnitTests.CommandsTests
{
    public class UserSettingsCommandTests
    {
        [Fact]
        public void LoadUserSettingsCommand_Execute_SetsViewModelVolumeToSettingsVolume()
        {
            // arrange
            var viewModel = new Mock<IAudioVolume>();
            viewModel.SetupProperty(x => x.Volume, 0);

            var settingsProvider = new Mock<IAudioPlayerSettingsProvider>();
            settingsProvider.SetupProperty(x => x.Volume, 0.75);

            var command = new LoadUserSettingsCommand(
                viewModel: viewModel.Object,
                audioPlayerSettingsProvider: settingsProvider.Object
            );

            // act
            command.Execute(null);

            // assert
            Assert.Equal(settingsProvider.Object.Volume, viewModel.Object.Volume);
            viewModel.VerifySet(x => x.Volume = settingsProvider.Object.Volume, Times.Once);
        }
    }
}
