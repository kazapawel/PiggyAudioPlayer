using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf.Controls
{
    /// <summary>
    /// Interaction logic for PositionSlider.xaml
    /// </summary>
    public partial class PositionSlider : UserControl
    {
        public double SliderValue
        {
            get { return (double)GetValue(SliderValueProperty); }
            set { SetValue(SliderValueProperty, value); }
        }

        public static readonly DependencyProperty SliderValueProperty =
            DependencyProperty.Register("SliderValue", typeof(double), typeof(PositionSlider), new PropertyMetadata((double)0));

        public PositionSlider()
        {
            InitializeComponent();
        }

        private void slider_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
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

        private void slider_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if(sender != null)
            {
                var slider = sender as Slider;
                slider.ReleaseMouseCapture();
            }
        }

        private void sliderDefault_DragEnter(object sender, DragEventArgs e)
        {
            Debug
        }

        private void sliderDefault_DragLeave(object sender, DragEventArgs e)
        {

        }

        private void sliderDefault_Drop(object sender, DragEventArgs e)
        {

        }
    }
}
