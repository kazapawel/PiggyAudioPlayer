using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf.View.Controls
{
    /// <summary>
    /// Interaction logic for PositionSlider.xaml
    /// </summary>
    public partial class PositionSlider : UserControl
    {
        /// <summary>
        ///     Property for child slider binding.
        /// </summary>
        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set 
            { 
                SetValue(ValueProperty, value);
                SetChildSliderValue(value); // binding is not working so do it manually
            }
        }
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register("Value", typeof(double), typeof(PositionSlider), new PropertyMetadata((double)0));

        /// <summary>
        ///     Property for viewmodel binding.
        /// </summary>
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

        /// <summary>
        ///     Sets SliderValue with Value.
        /// </summary>
        private static void SliderValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is null)
                return;

            var positionSlider = sender as PositionSlider;
            positionSlider.Value = positionSlider.SliderValue;
        }
        
        /// <summary>
        ///     Parent for IsEnabled property.
        /// </summary>
        public bool ThumbEnabled
        {
            get { return (bool)GetValue(ThumbEnabledProperty); }
            set { SetValue(ThumbEnabledProperty, value); }
        }
        public static readonly DependencyProperty ThumbEnabledProperty =
            DependencyProperty.Register("ThumbEnabled", typeof(bool), typeof(PositionSlider), new PropertyMetadata(null));

        /// <summary>
        ///     Default constructor.
        /// </summary>
        public PositionSlider()
        {
            InitializeComponent();
        }

        /// <summary>
        ///     Sets child slider value based on mouse/track position.
        /// </summary>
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

        /// <summary>
        ///     Gets child slider value and assigns it to SliderValue.
        /// </summary>
        private void OnPreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is null)
                return;

            SliderValue = (sender as Slider).Value;
            (sender as Slider).ReleaseMouseCapture();
        }

        /// <summary>
        ///     Sets child slider value.
        /// </summary>
        private void SetChildSliderValue(double value)
        {
            // to prevent unwanted slider update when slider is dragged by mouse
            // 0 check - when mouse is double clicked, state do not refresh fast enough so button is still seen as pressed
            if (System.Windows.Input.Mouse.LeftButton == MouseButtonState.Pressed && value != 0 || value is double.NaN) 
                return;
            
            childSlider.Value = value;
        }
    }
}
