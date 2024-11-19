using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PiggyAudioPlayer.Desktop.Wpf.UserSettings
{
    public class UserSettingsService
    {
        private Configuration _configuration;
        private DownloadSettings _downloadSettings;

        public string DownloadDirectory
        {
            get => _downloadSettings.DownloadDirectory;
            set => _downloadSettings.DownloadDirectory = value;
        }

        public string FfmpegPath
        {
            get => _downloadSettings.FfmpegPath;
            set => _downloadSettings.FfmpegPath = value;
        }

        public UserSettingsService()
        {
            LoadSettings();
        }

        private void LoadSettings()
        {
            _configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            if (_configuration.Sections["download_settings"] is null)
            {
                _configuration.Sections.Add("download_settings", new DownloadSettings());
            }

            _downloadSettings = _configuration.GetSection("download_settings") as DownloadSettings;
        }

        public void SaveSettings()
        {
            _downloadSettings.DownloadDirectory = DownloadDirectory;
            _downloadSettings.FfmpegPath = FfmpegPath;
            _configuration.Save();
        }
    }
}
