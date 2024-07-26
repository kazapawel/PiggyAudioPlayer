using AudioPlayerEngine;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;
using System.Windows;

namespace PiggyAudioPlayer.Desktop.Wpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            var audioPlayerService = new AudioPlayerService();
            var audioPlayerViewModel = new AudioPlayerViewModel(audioPlayerService);
            var mainViewModel = new MainViewModel(audioPlayerViewModel);

            MainWindow = new MainWindow { DataContext = mainViewModel };
            MainWindow.Show();

            base.OnStartup(e);
        }
    }

}
