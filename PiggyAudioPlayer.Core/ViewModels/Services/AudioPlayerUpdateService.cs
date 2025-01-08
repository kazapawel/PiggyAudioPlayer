using Timer = System.Timers.Timer;

namespace PiggyAudioPlayer.Core.ViewModels.Services
{
    /// <summary>
    /// Viewmodel updater class. It uses System.Timers.Timer to update viewmodel properties every time interval.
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
            _timer.Elapsed += OnElapsed;
        }

        public void StartTimer()
        {
            _timer.Start();

            _viewModel.NotifyPropertyChanged(nameof(_viewModel.TimeTotal));
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.TimeCurrent));
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.Position));
         //   _viewModel.NotifyPropertyChanged(nameof(_viewModel.IsNotStopped));
        }

        public void StopTimer()
        {
            _timer?.Stop();

            _viewModel.NotifyPropertyChanged(nameof(_viewModel.TimeTotal));
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.TimeCurrent));
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.Position));
           // _viewModel.NotifyPropertyChanged(nameof(_viewModel.IsNotStopped));
        }

        private void OnElapsed(object? sender, EventArgs e)
        {
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.TimeCurrent));
            _viewModel.NotifyPropertyChanged(nameof(_viewModel.Position));
        }
    }
}
