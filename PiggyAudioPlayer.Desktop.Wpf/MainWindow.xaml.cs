using PiggyAudioPlayer.Desktop.Wpf.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        ///     Sets volume slider value based on mouse/track position.
        /// </summary>
        //private void OnMouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        //{
        //    var slider = sender as Slider;

        //    // gets track from slider template
        //    var track = slider.Template.FindName("PART_Track", slider) as Track;

        //    if (e.LeftButton == MouseButtonState.Pressed && slider != null)
        //    {
        //        // captures mouse to prevent mouse movement overlaping
        //        slider.CaptureMouse();

        //        // sets slider's value based on mouse/track position
        //        slider.Value = track.ValueFromPoint(e.GetPosition(track));
        //    }
        //}

        ///// <summary>
        /////     Gets child slider value and assigns it to SliderValue.
        ///// </summary>
        //private void OnPreviewMouseUp(object sender, MouseButtonEventArgs e)
        //{
        //    if (sender is null)
        //        return;

        //    (sender as Slider).ReleaseMouseCapture();
        //}

        //private void ListBoxItem_PreviewMouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        //{
        //    var b = 2;
        //}
    }
}