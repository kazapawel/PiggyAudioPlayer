using System.Configuration;

namespace PiggyAudioPlayer.Wpf.UserSettings
{
    public class PlaylistSettings : ConfigurationSection
    {
        [ConfigurationProperty("path")]
        public string Path
        {
            get => (string)this["path"];
            set => this["path"] = value;
        }
    }
}
