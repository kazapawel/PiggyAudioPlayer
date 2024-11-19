using System.Configuration;

namespace PiggyAudioPlayer.Desktop.Wpf.UserSettings
{
    public class UserSettingsService
    {
        private Configuration _configuration;
        private AudioPlayerSettings _audioPlayerSettings;

        public double Volume
        {
            get => _audioPlayerSettings.Volume;
            set => _audioPlayerSettings.Volume = value;
        }

        public UserSettingsService()
        {
            LoadSettings();
        }

        private void LoadSettings()
        {
            _configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            if (_configuration.Sections["volume"] is null)
            {
                _configuration.Sections.Add("volume", new AudioPlayerSettings());
            }

            _audioPlayerSettings = _configuration.GetSection("volume") as AudioPlayerSettings;
        }

        public void SaveSettings()
        {
            _audioPlayerSettings.Volume = Volume;
            _configuration.Save();
        }
    }
}
