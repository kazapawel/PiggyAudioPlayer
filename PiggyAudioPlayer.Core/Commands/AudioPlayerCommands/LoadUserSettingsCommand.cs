using PiggyAudioPlayer.Core.Commands.Base;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;

namespace PiggyAudioPlayer.Core.Commands.AudioPlayerCommands
{
    public class LoadUserSettingsCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;
        private readonly IAudioPlayerSettingsProvider _audioPlayerSettings;

        public LoadUserSettingsCommand(
            AudioPlayerViewModel viewModel,
            IAudioPlayerSettingsProvider audioPlayerSettings
        )
        {
            _viewModel = viewModel;
            _audioPlayerSettings = audioPlayerSettings;
        }

        public override void Execute(object parameter)
        {
            _viewModel.Volume = _audioPlayerSettings.Volume;
        }
    }
}
