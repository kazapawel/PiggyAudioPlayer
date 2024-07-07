using PiggyAudioPlayer.Desktop.Wpf.ViewModels;
using System.Globalization;
using System.Windows.Data;

namespace PiggyAudioPlayer.Desktop.Wpf.Converters
{
    /// <summary>
    /// Used for disabling slider thumb when audio player is stopped.
    /// </summary>
    public class AudioPlayerStateToBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var a = value is AudioPlayerState.Playing || value is AudioPlayerState.Paused;
            var b = !(value is AudioPlayerState.Stopped);
            return a;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // dont need that method
            throw new NotImplementedException();
        }
    }
}
