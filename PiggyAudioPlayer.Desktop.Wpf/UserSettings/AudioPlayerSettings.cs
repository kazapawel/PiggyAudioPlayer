using System.Configuration;

namespace PiggyAudioPlayer.Desktop.Wpf.UserSettings
{
    public class AudioPlayerSettings : ConfigurationSection
    {
        [ConfigurationProperty("volume", DefaultValue = 50d)]
        public double Volume
        {
            get => (double)this["volume"];
            set => this["volume"] = value;
        }
    }
}
