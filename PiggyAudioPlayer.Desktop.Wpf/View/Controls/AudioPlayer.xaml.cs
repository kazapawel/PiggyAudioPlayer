using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf.View.Controls
{
    /// <summary>
    /// Interaction logic for AudioPlayer.xaml
    /// </summary>
    public partial class AudioPlayer : UserControl
    {
        public ICommand UserControlLoadedCommand
        {
            get { return (ICommand)GetValue(UserControlLoadedCommandProperty); }
            set { SetValue(UserControlLoadedCommandProperty, value); }
        }
        public static readonly DependencyProperty UserControlLoadedCommandProperty =
            DependencyProperty.Register("UserControlLoadedCommand", typeof(ICommand), typeof(AudioPlayer), new PropertyMetadata(null));

        public AudioPlayer()
        {
            InitializeComponent();
        }

        private void OnUserControlLoaded(object sender, System.Windows.RoutedEventArgs e)
        {
            UserControlLoadedCommand?.Execute(null);
        }
    }
}
