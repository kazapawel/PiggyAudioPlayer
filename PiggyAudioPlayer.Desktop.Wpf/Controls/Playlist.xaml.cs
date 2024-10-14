using Microsoft.Win32;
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
        public ICommand LoadItemsCommand
        {
            get { return (ICommand)GetValue(LoadItemsCommandProperty); }
            set { SetValue(LoadItemsCommandProperty, value); }
        }
        public static readonly DependencyProperty LoadItemsCommandProperty =
            DependencyProperty.Register("LoadItemsCommand", typeof(ICommand), typeof(Playlist), new PropertyMetadata(null));

        public ICommand DoubleClickCommand
        {
            get { return (ICommand)GetValue(DoubleClickCommandProperty); }
            set { SetValue(DoubleClickCommandProperty, value); }
        }
        public static readonly DependencyProperty DoubleClickCommandProperty =
            DependencyProperty.Register("DoubleClickCommand", typeof(ICommand), typeof(Playlist), new PropertyMetadata(null));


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
        public ICommand AddFilesCommand
        {
            get { return (ICommand)GetValue(AddFilesCommandProperty); }
            set { SetValue(AddFilesCommandProperty, value); }
        }
        public static readonly DependencyProperty AddFilesCommandProperty =
            DependencyProperty.Register("AddFilesCommand", typeof(ICommand), typeof(Playlist), new PropertyMetadata(null));

        /// <summary>
        ///     Default constructor
        /// </summary>
        public Playlist()
        {
            InitializeComponent();
        }

        private void ListBoxItem_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is null) return;

            var item = sender as ListBoxItem;
            DoubleClickCommand?.Execute(item?.DataContext);
        }

        /// <summary>
        ///     Invokes LoadItemsCommand.
        /// </summary>
        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadItemsCommand?.Execute(null);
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
            AddFilesCommand?.Execute(null);
        }

        #endregion
    }
}
