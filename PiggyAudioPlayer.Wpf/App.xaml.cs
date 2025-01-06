using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Services;
using PiggyAudioPlayer.Core.ViewModels.Stores;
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

            var audioPlayerService = new AudioPlayerService(new NAudioService());
            var playlistRepository = new PlaylistRepository();
            var metadataRepository = new AudioFileMetadataRepository();
            var eventService = new AudioPlayerExtendedEventService();
            var audioProvider = new AudioProviderStore();
            var userSettingsService = new UserSettingsService();

            // viewmodels:
            
            var audioPlayerViewModel = new AudioPlayerViewModel(
                audioPlayerService, 
                audioProvider, 
                eventService,
                userSettingsService
            );

            var playlistViewModel = new PlaylistViewModel(
                playlistRepository, 
                metadataRepository, 
                audioPlayerService, 
                eventService, 
                audioProvider, 
                userSettingsService
            );

            var audioFileViewModel = new AudioFileViewModel(
                audioPlayerService, 
                audioProvider, 
                metadataRepository
            );
            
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
