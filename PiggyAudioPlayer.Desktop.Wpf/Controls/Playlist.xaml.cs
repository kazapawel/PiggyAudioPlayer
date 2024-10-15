using Microsoft.Win32;
using PiggyAudioPlayer.Desktop.Wpf.ViewModels;
using System.IO;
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
        public ICommand UserControlLoadedCommand
        {
            get { return (ICommand)GetValue(UserControlLoadedCommandProperty); }
            set { SetValue(UserControlLoadedCommandProperty, value); }
        }
        public static readonly DependencyProperty UserControlLoadedCommandProperty =
            DependencyProperty.Register("UserControlLoadedCommand", typeof(ICommand), typeof(Playlist), new PropertyMetadata(null));

        public object DoubleClickedItem
        {
            get { return (object)GetValue(DoubleClickedItemProperty); }
            set { SetValue(DoubleClickedItemProperty, value); }
        }

        // Using a DependencyProperty as the backing store for DoubleClickedItem.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty DoubleClickedItemProperty =
            DependencyProperty.Register("DoubleClickedItem", typeof(object), typeof(Playlist), new PropertyMetadata(null));




        //public ICommand DoubleClickCommand
        //{
        //    get { return (ICommand)GetValue(DoubleClickCommandProperty); }
        //    set { SetValue(DoubleClickCommandProperty, value); }
        //}
        //public static readonly DependencyProperty DoubleClickCommandProperty =
        //    DependencyProperty.Register("DoubleClickCommand", typeof(ICommand), typeof(Playlist), new PropertyMetadata(null));


        public IEnumerable<string> IncomingFiles
        {
            get { return (IEnumerable<string>)GetValue(IncomingFilesProperty); }
            set { SetValue(IncomingFilesProperty, value); }
        }
        public static readonly DependencyProperty IncomingFilesProperty =
            DependencyProperty.Register("IncomingFiles", typeof(IEnumerable<string>), typeof(Playlist), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        /// <summary>
        /// 
        /// </summary>
        //public ICommand AddFilesCommand
        //{
        //    get { return (ICommand)GetValue(AddFilesCommandProperty); }
        //    set { SetValue(AddFilesCommandProperty, value); }
        //}
        //public static readonly DependencyProperty AddFilesCommandProperty =
        //    DependencyProperty.Register("AddFilesCommand", typeof(ICommand), typeof(Playlist), new PropertyMetadata(null));

        /// <summary>
        ///     Default constructor
        /// </summary>
        public Playlist()
        {
            InitializeComponent();
        }

        /// <summary>
        ///     Invokes UserControlLoadedCommand.
        /// </summary>
        private void OnUserControlLoaded(object sender, RoutedEventArgs e)
        {
            UserControlLoadedCommand?.Execute(null);
        }

        /// <summary>
        ///     Sets DoubleClikedItem.
        /// </summary>
        private void OnListBoxItemMouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is null) return;

            var item = sender as ListBoxItem;
            DoubleClickedItem = item.DataContext;

            //DoubleClickCommand?.Execute(item?.DataContext);
        }

        #region ADD FILES TO PLAYLIST / DRAG AND DROP FILES INTO PLAYLIST

        /// <summary>
        ///     Opens new file dialog for files selection.
        /// </summary>
        private void OnAddFilesButtonClick(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Add files",

                // enables selection of multiple files
                Multiselect = true,

                // sets filter for files that can be chosen
                Filter = "Audio files |*.mp3;*.wav;*.aiff;*.sami;*.smi;*.m4a;*.m4v;*.mov;*.mp4;*.avi;*.aac;*.adts;*.asf;*.wma;*.wmv;*.3g2;*.3gp;*.3gp2;*.3gpp"
            };

            // if user selects files and presses OK
            if (dialog.ShowDialog() == true)
            {
                // gets names of all selected files and sends them to property
                AddFiles(dialog.FileNames);
            }
        }

        /// <summary>
        ///     Executes add files command. 
        /// </summary>
        private void AddFiles(IEnumerable<string> files)
        {
            // TO DO: this collections maybe should come from viewmodel
            var extensions = new string[]
            {
                ".mp3",
                ".wav",
                ".aiff",
                ".sami",
                ".smi",
                ".m4a",
                ".m4v",
                ".mov",
                ".mp4",
                ".avi",
                ".aac",
                ".adts",
                ".asf",
                ".wma",
                ".wmv",
                ".3g2",
                ".3gp",
                ".3gp2",
                ".3gpp"
            };

            IncomingFiles = files.Where(x => extensions.Contains(Path.GetExtension(x)));
            //AddFilesCommand?.Execute(null);
        }

        #endregion
    }
}
