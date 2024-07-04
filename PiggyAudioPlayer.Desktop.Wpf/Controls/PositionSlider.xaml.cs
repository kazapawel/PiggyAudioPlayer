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
        private double _internalValue;
        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set 
            { 
                SetValue(ValueProperty, value);
                SetChildSliderValue(value);
            }
        }

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register("Value", typeof(double), typeof(PositionSlider), new PropertyMetadata((double)0));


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

        private static void SliderValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is null)
                return;

            var positionSlider = sender as PositionSlider;
            positionSlider.Value = positionSlider.SliderValue;
            var isLeftButtonPressed = System.Windows.Input.Mouse.LeftButton == MouseButtonState.Pressed;
        }


        public PositionSlider()
        {
            InitializeComponent();
        }

        private void OnMouseMove(object sender, System.Windows.Input.MouseEventArgs e)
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

        private void OnMouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            //if (sender is null)
            //    return;

            //(sender as Slider).ReleaseMouseCapture();
        }

        private void OnPreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is null)
                return;

            SliderValue = (sender as Slider).Value;
            (sender as Slider).ReleaseMouseCapture();
        }

        private void SetChildSliderValue(double value)
        {
            sliderDefault.Value = value;
        }
    }
}
