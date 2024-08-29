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
            var loadedAudioStore = new LoadedAudioStore();
            var audioPlayerEventService = new AudioPlayerEventService();
            var audioPlayerService = new AudioPlaybackService();

            var audioPlayerViewModel = new AudioPlayerViewModel(
                audioPlayerService,
                audioPlayerEventService,
                loadedAudioStore
            );

            // PLAYLIST
            var playlistRepository = new PlaylistRepositoryTest();
            var playlistManagerService = new PlaylistManagerService(
                playlistRepository,
                loadedAudioStore,
                audioPlayerEventService
            );
            var playlistViewModel = new PlaylistManagerViewModel(playlistManagerService);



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
