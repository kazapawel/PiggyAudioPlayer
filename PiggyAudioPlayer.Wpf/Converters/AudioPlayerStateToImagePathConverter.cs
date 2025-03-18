using PiggyAudioPlayer.Core.ViewModels;
using System.Globalization;
using System.Windows.Data;

namespace PiggyAudioPlayer.Wpf.Converters
{
    class AudioPlayerStateToImagePathConverter : IValueConverter
    {
        //public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        //{
        //    return (bool)value 
        //        ? "pack://application:,,,/Images/Transport/pause_modern.png" 
        //        : "pack://application:,,,/Images/Transport/play_modern.png";
        //}

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (AudioPlayerState)value == AudioPlayerState.Playing
                ? "pack://application:,,,/Images/Transport/pause_modern.png"
                : "pack://application:,,,/Images/Transport/play_modern.png";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (string)value != "pack://application:,,,/Images/Transport/play_modern.png";
        }
    }
}
