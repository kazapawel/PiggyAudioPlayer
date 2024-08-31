using PiggyAudioPlayer.Desktop.Wpf.ViewModels;
using System.Windows.Threading;

namespace PiggyAudioPlayer.Desktop.Wpf.Services
{
    public class TimerService
    {
        private readonly DispatcherTimer _timer;
        private readonly AudioPlayerViewModel _viewModel;

        public TimerService(AudioPlayerViewModel viewModel)
        {
            _viewModel = viewModel;
        }

        internal void StartTimer()
        {
            _timer.Start();

            // updates total time on startup
            _viewModel.OnPropertyChanged(nameof(_viewModel.TimeTotal));

            // updates current time on startup - reset to 00:00;
            _viewModel.OnPropertyChanged(nameof(_viewModel.TimeCurrent));

            // updates audio position
            _viewModel.OnPropertyChanged(nameof(_viewModel.Position));
        }

        internal void StopTimer()
        {
            _timer?.Stop();

            // updates current time
            _viewModel.OnPropertyChanged(nameof(_viewModel.TimeCurrent));

            // updates total time
            _viewModel.OnPropertyChanged(nameof(_viewModel.TimeTotal));

            // updates audio position
            _viewModel.OnPropertyChanged(nameof(_viewModel.Position));
        }

        internal void TimerTick(object? sender, EventArgs e)
        {
            // updates current time
            _viewModel.OnPropertyChanged(nameof(_viewModel.TimeCurrent));

            // updates position
            _viewModel.OnPropertyChanged(nameof(_viewModel.Position));
        }
    }
}
