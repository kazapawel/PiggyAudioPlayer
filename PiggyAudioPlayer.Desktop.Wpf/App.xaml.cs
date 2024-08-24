using AudioPlayerEngine;
using PiggyAudioPlayer.Desktop.Wpf.Models;
using PiggyAudioPlayer.Desktop.Wpf.Services;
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
            var loadedAudioStore = new LoadedAudioService();

            var audioPlayerService = new AudioPlayerService();
            var audioPlayerViewModel = new AudioPlayerViewModel(audioPlayerService, loadedAudioStore);

            var playlistService = new PlaylistRepositoryTest();
            var playlistViewModel = new PlaylistManagerViewModel(playlistService, loadedAudioStore);

            var settingsViewModel = new SettingsViewModel();

            var mainViewModel = new MainViewModel(
                audioPlayerViewModel,
                playlistViewModel,
                settingsViewModel
            );

            MainWindow = new MainWindow { DataContext = mainViewModel };
            MainWindow.Show();

            base.OnStartup(e);
        }
    }

}
