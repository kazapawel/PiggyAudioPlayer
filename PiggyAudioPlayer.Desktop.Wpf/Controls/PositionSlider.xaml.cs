using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf.Controls
{
    /// <summary>
    /// Interaction logic for PositionSlider.xaml
    /// </summary>
    public partial class PositionSlider : System.Windows.Controls.UserControl
    {
        //static PositionSlider()
        //{
        //    DefaultStyleKeyProperty.OverrideMetadata(typeof(PositionSlider), new FrameworkPropertyMetadata(typeof(PositionSlider)));

        //}
        public double SliderValue
        {
            get { return (double)GetValue(SliderValueProperty); }
            set 
            { 
                SetValue(SliderValueProperty, value);
            }
        }

        public static readonly DependencyProperty SliderValueProperty = DependencyProperty.Register(
            "SliderValue",
            typeof(double),
            typeof(PositionSlider),
            new FrameworkPropertyMetadata(
                (double)0,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                SliderValueChanged
            )
        );
            
            //new PropertyMetadata((double)0),
            //SliderValueChanged
        
        public PositionSlider()
        {
            InitializeComponent();
        }

        private static void SliderValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {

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
            if (sender is null)
                return;

            var slider = sender as Slider;
            slider.ReleaseMouseCapture();
        }
        private void sliderDefault_DragStarted(object sender, DragStartedEventArgs e)
        {
            var thumb = sender as Thumb;
            Debug.WriteLine("drag started");
        }
    }
}
