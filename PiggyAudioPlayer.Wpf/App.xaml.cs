using Microsoft.Extensions.DependencyInjection;
using PiggyAudioPlayer.Core.Abstractions;
using PiggyAudioPlayer.Core.ViewModels;
using PiggyAudioPlayer.Core.ViewModels.Communication;
using PiggyAudioPlayer.Core.ViewModels.Interfaces;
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
            var services = new ServiceCollection();
            
            services.AddScoped<IAudioPlayerService, NAudioService>();
            services.AddScoped<IPlaylistRepository, PlaylistRepository>();
            services.AddScoped<IAudioFileService, AudioFileService>();
            services.AddSingleton<AudioPlayerEventService>();
            services.AddScoped<AudioFileStore>();
            services.AddSingleton<IAudioPlayerSettingsProvider, UserSettingsService>();
            services.AddSingleton<IPlaylistSettingsProvider, UserSettingsService>();

            services.AddSingleton<MainWindow>();
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<AudioPlayerViewModel>();
            services.AddSingleton<PlaylistViewModel>();
            services.AddSingleton<AudioFileDetailsViewModel>();

            var provider = services.BuildServiceProvider();
            MainWindow = provider.GetRequiredService<MainWindow>();
            MainWindow.Show();

            base.OnStartup(e);
        }
    }
}
