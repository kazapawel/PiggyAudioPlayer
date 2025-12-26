using PiggyAudioPlayer.Core.Abstractions;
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
            var metadataRepository = new AudioFileMetadataRepository();
            var eventService = new AudioPlayerEventService();
            var audioProvider = new AudioProviderStore();
            var fileEnumarotr = new FileEnumerator();
            var extensionProvider = new SupportedFileExtensionProvider();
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
                fileEnumarotr,
                extensionProvider,
                eventService 
            );

            var audioFileViewModel = new AudioFileViewModel(
                metadataRepository, 
                audioProvider,
                eventService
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
