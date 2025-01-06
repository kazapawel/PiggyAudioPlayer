using PiggyAudioPlayer.Core.ViewModels.Interfaces;
using System.Configuration;

namespace PiggyAudioPlayer.Wpf.UserSettings
{
    public class UserSettingsService : IPlaylistSettingsProvider, IAudioPlayerSettingsProvider
    {
        private Configuration _configuration;
        private AudioPlayerSettings _audioPlayerSettings;
        private PlaylistSettings _playlistSettings;

        public double Volume
        {
            get => _audioPlayerSettings.Volume;
            set
            {
                _audioPlayerSettings.Volume = value;
                SaveSettings(); // TO DO: not here
            }
        }

        public string PlaylistPath
        {
            get => _playlistSettings.Path;
            set
            {
                _playlistSettings.Path = value;
                SaveSettings(); // TO DO: not here
            }
        }

        public UserSettingsService()
        {
            LoadSettings();
        }

        public void SaveSettings()
        {
            _configuration.Save();
        }

        private void LoadSettings()
        {
            _configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            LoadAudioPlayerSettings();
            LoadPlaylistSettings();
        }

        private void LoadAudioPlayerSettings()
        {
            if (_configuration.Sections["audioPlayerSettings"] is null)
            {
                _configuration.Sections.Add("audioPlayerSettings", new AudioPlayerSettings());
            }

            _audioPlayerSettings = _configuration.GetSection("audioPlayerSettings") as AudioPlayerSettings;
        }

        private void LoadPlaylistSettings()
        {
            if (_configuration.Sections["playlistSettings"] is null)
            {
                _configuration.Sections.Add("playlistSettings", new PlaylistSettings());
            }

            _playlistSettings = _configuration.GetSection("playlistSettings") as PlaylistSettings;
        }
    }
}
