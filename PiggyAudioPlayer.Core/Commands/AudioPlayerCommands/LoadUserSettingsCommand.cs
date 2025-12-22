using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class LoadUserSettingsCommand : CommandBase
    {
        private readonly IAudioVolume _viewModel;
        private readonly IAudioPlayerSettingsProvider _audioPlayerSettingsProvider;

        public LoadUserSettingsCommand(
            IAudioVolume viewModel,
            IAudioPlayerSettingsProvider audioPlayerSettingsProvider
        )
        {
            _viewModel = viewModel;
            _audioPlayerSettingsProvider = audioPlayerSettingsProvider;
        }

        public override void Execute(object parameter)
        {
            _viewModel.Volume = _audioPlayerSettingsProvider.Volume;
        }
    }
}
