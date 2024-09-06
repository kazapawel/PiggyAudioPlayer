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
        public App()
        {
                
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            // services
            var loadedAudioStore = new LoadedAudioStore();
            var audioPlayerService = new AudioPlayerService(new NAudioWrapper());

            var audioPlayerViewModel = new AudioPlayerViewModel(
                audioPlayerService,
                loadedAudioStore
            );

            // PLAYLIST
            var playlistRepository = new AudioTrackService();
            var playlistManagerService = new PlaylistManagerService(
                playlistRepository,
                loadedAudioStore,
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
