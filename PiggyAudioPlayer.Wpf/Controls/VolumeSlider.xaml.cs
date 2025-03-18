using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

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

        private void VolumeSlider_MouseLeftButtonUp(object sender, MouseButtonEventArgs e) => SliderMouseLeftButtonUp(sender as Slider);

        private void SliderMouseLeftButtonUp(Slider slider)
        {
            if (slider != null)
                slider.ReleaseMouseCapture();
        }

        private void VolumeSlider_MouseMove(object sender, MouseEventArgs e) => SliderMouseMove(sender as Slider, e);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="slider"></param>
        /// <param name="e"></param>
        private void SliderMouseMove(Slider slider, MouseEventArgs e)
        {
            //Gets track from slider template
            var track = slider.Template.FindName("PART_Track", slider) as Track;

            if (e.LeftButton == MouseButtonState.Pressed && slider != null)
            {
                //Captures mouse to prevent mouse movement overlaping
                slider.CaptureMouse();

                //Sets slider's value based on mouse/track position
                slider.Value = track.ValueFromPoint(e.GetPosition(track));
            }
        }
    }
}
