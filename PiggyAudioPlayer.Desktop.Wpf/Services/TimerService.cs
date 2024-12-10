using PiggyAudioPlayer.Core.ViewModels;
using System.Windows.Threading;

namespace PiggyAudioPlayer.Desktop.Wpf.ViewModels
{
    /// <summary>
    /// Viewmodel updater class. It uses DispatcherTimer to update viewmodel properties every time interval.
    /// </summary>
    public class TimerService
    {
        private readonly DispatcherTimer _timer;
        private readonly AudioPlayerViewModel _viewModel;

        public TimerService(AudioPlayerViewModel viewModel)
        {
            _viewModel = viewModel;

            _timer = new DispatcherTimer();
            _timer.Tick += new EventHandler(TimerTick);
            _timer.Interval = new TimeSpan(0, 0, 1);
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
