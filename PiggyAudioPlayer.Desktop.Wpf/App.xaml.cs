using AudioPlayerEngine;
using PiggyAudioPlayer.Desktop.Wpf.Model.Infrastructure;
using PiggyAudioPlayer.Desktop.Wpf.Services;
using PiggyAudioPlayer.Desktop.Wpf.UserSettings;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;
using System.Windows;
using TagLibSharpService;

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
            var playlistService = new PlaylistService(new PlaylistRepository(), new AudioFileMetadataService());
            var eventService = new AudioPlayerExtendedEventService();
            var audioProvider = new AudioProviderStore();
            var userSettingsService = new UserSettingsService();

            // viewmodels
            var audioPlayerViewModel = new AudioPlayerViewModel(audioPlayerService, audioProvider, eventService, userSettingsService);
            var playlistViewModel = new PlaylistViewModel(playlistService, audioPlayerService, eventService, audioProvider);
            var audioFileViewModel = new AudioFileViewModel(audioPlayerService, audioProvider, playlistService);
            var settingsViewModel = new SettingsViewModel();

            var mainViewModel = new MainViewModel(
                audioPlayerViewModel,
                playlistViewModel,
                audioFileViewModel,
                settingsViewModel
            );

            MainWindow = new MainWindow { DataContext = mainViewModel };
            MainWindow.Show();

            base.OnStartup(e);
        }
    }
}
