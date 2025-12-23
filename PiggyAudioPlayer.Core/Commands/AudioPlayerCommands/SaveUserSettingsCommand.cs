using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class SaveUserSettingsCommand : CommandBase
    {
        private readonly IAudioVolume _viewModel;
        private readonly IAudioPlayerSettingsProvider _audioPlayerSettingsProvider;

        public SaveUserSettingsCommand(
            IAudioVolume viewModel,
            IAudioPlayerSettingsProvider audioPlayerSettingsProvider
        )
        {
            _viewModel = viewModel;
            _audioPlayerSettingsProvider = audioPlayerSettingsProvider;
        }

        public override void Execute(object parameter)
        {
            _audioPlayerSettingsProvider.Volume = _viewModel.Volume;
        }
    }
}
