using Timer = System.Timers.Timer;

namespace PiggyAudioPlayer.Core.ViewModels
{
    /// <summary>
    /// Viewmodel updater class. It uses DispatcherTimer to update viewmodel properties every time interval.
    /// </summary>
    public class AudioPlayerUpdateService
    {
        private readonly Timer _timer;
        private readonly AudioPlayerViewModel _viewModel;

        public AudioPlayerUpdateService(
            AudioPlayerViewModel viewModel
        )
        {
            _viewModel = viewModel;

            _timer = new Timer { Interval = 1000 };
            _timer.Elapsed += TimerTick;
        }

        public void StartTimer()
        {
            _timer.Start();

            // updates total time on startup
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.TimeTotal));

            // updates current time on startup
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.TimeCurrent));

            // updates audio position
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.Position));

            // updates state flag
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.IsNotStopped));
        }

        public void StopTimer()
        {
            _timer?.Stop();

            // updates total time
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.TimeTotal));

            // updates current time
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.TimeCurrent));

            // updates audio position
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.Position));

            // updates state flag
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.IsNotStopped));
        }

        private void TimerTick(object? sender, EventArgs e)
        {
            // updates current time
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.TimeCurrent));

            // updates position
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.Position));
        }
    }
}
