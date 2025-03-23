using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace PiggyAudioPlayer.Wpf.Controls
{
    /// <summary>
    /// Interaction logic for VolumeSlider.xaml
    /// </summary>
    public partial class VolumeSlider : UserControl
    {
        public VolumeSlider()
        {
            InitializeComponent();
        }

        /// <summary>
        ///     Releases mouse capture.
        /// </summary>
        private void OnMouseLeftButtonUp(object sender, MouseEventArgs e)
        {
            var slider = sender as Slider;

            if (slider != null)
                slider.ReleaseMouseCapture();
        }

        /// <summary>
        ///     Drags slider if left button is pressed.
        /// </summary>
        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            var slider = sender as Slider;

            // gets track from slider template
            var track = slider.Template.FindName("PART_Track", slider) as Track;

            if (e.LeftButton == MouseButtonState.Pressed && slider != null)
            {
                // captures mouse to prevent mouse movement overlaping
                slider.CaptureMouse();

                // sets slider's value based on mouse/track position
                slider.Value = track.ValueFromPoint(e.GetPosition(track));
            }
        }
    }
}
