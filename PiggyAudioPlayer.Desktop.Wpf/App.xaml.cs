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
            // services
            var loadedAudioService = new LoadedAudioService();
            var audioPlayerEventService = new AudioPlayerEventService();
            var audioPlayerService = new AudioPlaybackService();
            var playlistService = new PlaylistRepositoryTest();

            // viewmodels
            var audioPlayerViewModel = new AudioPlayerViewModel(
                audioPlayerService,
                audioPlayerEventService,
                loadedAudioService
            );

            var playlistViewModel = new PlaylistManagerViewModel(
                playlistService, 
                loadedAudioService,
                audioPlayerEventService
            );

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
