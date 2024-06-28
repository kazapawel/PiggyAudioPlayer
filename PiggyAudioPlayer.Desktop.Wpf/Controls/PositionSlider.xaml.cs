using System.Diagnostics;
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
        private bool isDragging;

        public double SliderValue
        {
            get => (double)GetValue(SliderValueProperty);
            set => SetValue(SliderValueProperty, value);
        }

        public static readonly DependencyProperty SliderValueProperty = DependencyProperty.Register(
            "SliderValue",
            typeof(double),
            typeof(PositionSlider),
            new FrameworkPropertyMetadata(
                (double)0,
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                SliderValueChanged)
        );





        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register("Value", typeof(double), typeof(PositionSlider), new PropertyMetadata((double)0));

        //new PropertyMetadata((double)0),
        //SliderValueChanged

        public PositionSlider()
        {
            InitializeComponent();
        }

        private static void SliderValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {

            var isLeftButtonPressed = System.Windows.Input.Mouse.LeftButton == MouseButtonState.Pressed;
            var a = sender as PositionSlider;
            a.Value = a.SliderValue;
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
            isDragging = true;
            Debug.WriteLine("drag started");
        }

        private void sliderDefault_DragCompleted(object sender, DragCompletedEventArgs e)
        {
            var thumb = sender as Thumb;
            isDragging = false;
        }
    }
}
