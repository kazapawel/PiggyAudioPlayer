using PiggyAudioPlayer.Desktop.Wpf.Commands.Base;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;
using System.Diagnostics;

namespace PiggyAudioPlayer.Desktop.Wpf.Commands
{
    public class StopAudioCommand : CommandBase
    {
        private readonly AudioPlayerViewModel _viewModel;

        public StopAudioCommand(AudioPlayerViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        public override void Execute(object parameter)
        {
            _viewModel.AudioPlayer.StopAudio();
            _viewModel.StopTimer();

            Debug.WriteLine("Stopped");
        }
    }
}
