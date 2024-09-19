using AudioPlayerEngine;
using PiggyAudioPlayer.Desktop.Wpf.Models.Application;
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
            var audioPlayerService = new AudioPlayerService(new NAudioWrapper());
            var playlistService = new PlaylistService(new PlaylistRepository());
            var eventService = new AudioPlayerExtendedEventService();
            var loadedTrackStore = new LoadedTrackStore();

            // viewmodels
            var audioPlayerViewModel = new AudioPlayerViewModel(audioPlayerService, playlistService, eventService, loadedTrackStore);
            var playlistViewModel = new PlaylistViewModel(playlistService, audioPlayerService, eventService, loadedTrackStore);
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
