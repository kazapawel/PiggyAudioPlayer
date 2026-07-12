using PiggyAudioPlayer.Core.ViewModels;
using System.Windows;

namespace PiggyAudioPlayer.Wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();

            this.DataContext = viewModel;

            Drop += playlist.OnWindowDrop; // redirects drop event to playlist control so user can drop files anywhere
            KeyDown += playlist.OnWindowKeyDown;
            Closing += playlist.OnWindowClosing;
            Closing += audioPlayer.OnWindowClosing;
        }

        #region WINDOW OPERATIONS 

        /// <summary>
        /// Close window event handler
        /// </summary>
        private void OnCloseButtonClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Maximize window event handler // not used right now
        /// </summary>
        private void OnMaximizeButtonClick(object sender, RoutedEventArgs e)
        {
            this.WindowState = this.WindowState == WindowState.Maximized 
                ? WindowState.Normal 
                : WindowState.Maximized;
        }

        /// <summary>
        /// Minimize window event handler
        /// </summary>
        private void OnMinimizeButtonClick(object sender, RoutedEventArgs e)
        {
            this.WindowState = this.WindowState == WindowState.Minimized 
                ? WindowState.Normal 
                : WindowState.Minimized;
        }

        #endregion
    }
}