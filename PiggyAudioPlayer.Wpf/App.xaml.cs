using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Infrastructure;
using PiggyAudioPlayer.Wpf.UserSettings;
using System.Windows;

namespace PiggyAudioPlayer.Wpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // services:

            var audioPlayerService = new NAudioService();
            var playlistRepository = new PlaylistRepository();
            var metadataRepository = new AudioFileService();
            var eventService = new AudioPlayerEventService();
            var audioProvider = new AudioProviderStore();
            var userSettingsService = new UserSettingsService();

            // viewmodels:
            
            var audioPlayerViewModel = new AudioPlayerViewModel(
                audioPlayerService, 
                userSettingsService,
                audioProvider, 
                eventService
            );

            var playlistViewModel = new PlaylistViewModel(
                playlistRepository, 
                metadataRepository, 
                userSettingsService,
                audioProvider,
                eventService 
            );

            var audioFileDetailsViewModel = new AudioFileDetailsViewModel(
                audioProvider,
                eventService
            );
            
            var settingsViewModel = new SettingsViewModel();

            var mainViewModel = new MainViewModel(
                audioPlayerViewModel,
                playlistViewModel,
                audioFileDetailsViewModel,
                settingsViewModel
            );

            MainWindow = new MainWindow { DataContext = mainViewModel };
            MainWindow.Show();

            base.OnStartup(e);
        }
    }
}
