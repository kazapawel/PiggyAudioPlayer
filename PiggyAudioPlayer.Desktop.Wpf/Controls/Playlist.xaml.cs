using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PiggyAudioPlayer.Desktop.Wpf.Controls
{
    /// <summary>
    /// Interaction logic for Playlist.xaml
    /// </summary>
    public partial class Playlist : UserControl
    {
        //public ICommand LoadItemsCommand
        //{
        //    get { return (ICommand)GetValue(LoadItemsCommandProperty); }
        //    set { SetValue(LoadItemsCommandProperty, value); }
        //}
        //public static readonly DependencyProperty LoadItemsCommandProperty =
        //    DependencyProperty.Register("LoadItemsCommand", typeof(ICommand), typeof(Playlist), new PropertyMetadata(null));

        //public ICommand DoubleClickCommand
        //{
        //    get { return (ICommand)GetValue(DoubleClickCommandProperty); }
        //    set { SetValue(DoubleClickCommandProperty, value); }
        //}
        //public static readonly DependencyProperty DoubleClickCommandProperty =
        //    DependencyProperty.Register("DoubleClickCommand", typeof(ICommand), typeof(Playlist), new PropertyMetadata(null));

        public Playlist()
        {
            InitializeComponent();
        }

        private void ListBoxItem_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is null) return;

            var item = sender as ListBoxItem;
            //DoubleClickCommand?.Execute(item?.DataContext);
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            //LoadItemsCommand?.Execute(null);
        }
    }
}
