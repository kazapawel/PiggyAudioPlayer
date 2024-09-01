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
            return null;//  !(value is AudioPlayerState.Stopped);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // dont need that method
            throw new NotImplementedException();
        }
    }
}
