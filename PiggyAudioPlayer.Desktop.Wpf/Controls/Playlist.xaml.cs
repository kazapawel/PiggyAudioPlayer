using Microsoft.Win32;
using System.ComponentModel;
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
        #region DependencyProperties

        public ICommand UserControlLoadedCommand
        {
            get { return (ICommand)GetValue(UserControlLoadedCommandProperty); }
            set { SetValue(UserControlLoadedCommandProperty, value); }
        }
        public static readonly DependencyProperty UserControlLoadedCommandProperty =
            DependencyProperty.Register(
                "UserControlLoadedCommand",
                typeof(ICommand),
                typeof(Playlist),
                new PropertyMetadata(null)
            );

        public ICommand ClosingCommand
        {
            get { return (ICommand)GetValue(ClosingCommandProperty); }
            set { SetValue(ClosingCommandProperty, value); }
        }
        public static readonly DependencyProperty ClosingCommandProperty =
            DependencyProperty.Register(
                "ClosingCommand", 
                typeof(ICommand), 
                typeof(Playlist), 
                new PropertyMetadata(null)
            );

        public ICommand ClearPlaylistCommand
        {
            get { return (ICommand)GetValue(ClearPlaylistCommandProperty); }
            set { SetValue(ClearPlaylistCommandProperty, value); }
        }
        public static readonly DependencyProperty ClearPlaylistCommandProperty =
            DependencyProperty.Register(
                "ClearPlaylistCommand",
                typeof(ICommand),
                typeof(Playlist),
                new PropertyMetadata(null)
            );

        public ICommand IncomingFilesChangedCommand
        {
            get { return (ICommand)GetValue(IncomingFilesChangedCommandProperty); }
            set { SetValue(IncomingFilesChangedCommandProperty, value); }
        }
        public static readonly DependencyProperty IncomingFilesChangedCommandProperty =
            DependencyProperty.Register("IncomingFilesChangedCommand", typeof(ICommand), typeof(Playlist), new PropertyMetadata(null));


        public object DoubleClickedItem
        {
            get { return (object)GetValue(DoubleClickedItemProperty); }
            set { SetValue(DoubleClickedItemProperty, value); }
        }
        public static readonly DependencyProperty DoubleClickedItemProperty =
            DependencyProperty.Register(
                "DoubleClickedItem",
                typeof(object),
                typeof(Playlist),
                new PropertyMetadata(null)
            );

        public IEnumerable<string> IncomingFiles
        {
            get { return (IEnumerable<string>)GetValue(IncomingFilesProperty); }
            set { SetValue(IncomingFilesProperty, value); }
        }
        public static readonly DependencyProperty IncomingFilesProperty =
            DependencyProperty.Register(
                "IncomingFiles",
                typeof(IEnumerable<string>),
                typeof(Playlist),
                new FrameworkPropertyMetadata(null)
            );

        public object MovedItem
        {
            get { return (object)GetValue(MovedItemProperty); }
            set { SetValue(MovedItemProperty, value); }
        }
        public static readonly DependencyProperty MovedItemProperty =
            DependencyProperty.Register(
                "MovedItem",
                typeof(object),
                typeof(Playlist),
                new PropertyMetadata(null)
            );

        public object TargetItem
        {
            get { return (object)GetValue(TargetItemProperty); }
            set { SetValue(TargetItemProperty, value); }
        }
        public static readonly DependencyProperty TargetItemProperty =
            DependencyProperty.Register(
                "TargetItem",
                typeof(object),
                typeof(Playlist),
                new PropertyMetadata(null)
            );

        #endregion

        /// <summary>
        ///     Default constructor.
        /// </summary>
        public Playlist()
        {
            InitializeComponent();
        }

        #region PlaylistEventHandlers

        /// <summary>
        ///     Invokes UserControlLoadedCommand.
        /// </summary>
        private void OnUserControlLoaded(object sender, RoutedEventArgs e)
        {
            UserControlLoadedCommand?.Execute(null);
        }

        /// <summary>
        ///     Invokes ClearPlaylistCommand.
        /// </summary>
        private void OnClearButtonClick(object sender, RoutedEventArgs e)
        {
            ClearPlaylistCommand?.Execute(null);
        }

        /// <summary>
        ///     Sets DoubleClikedItem.
        /// </summary>
        private void OnListBoxItemMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is null)
                return;

            var item = sender as ListBoxItem;
            DoubleClickedItem = item.DataContext;
        }

        #endregion
        #region AddFilesToPlaylist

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
        }

        #endregion
        #region MainWindowEventsHandlers

        /// <summary>
        ///     Drag and drop handling. Sets IncomingFiles from drop data.
        /// </summary>
        public void OnWindowDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
                return;

            IncomingFiles = GetFiles((IEnumerable<string>)e.Data.GetData(DataFormats.FileDrop));

            IncomingFilesChangedCommand?.Execute(null);
        }

        /// <summary>
        /// 
        /// </summary>
        public void OnWindowKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Delete: removeItemsButton.Command?.Execute(playlistListbox.SelectedItems); break;
                //case Key.Space: this.playButton.Command?.Execute(null);break;
                //case Key.Enter: EnterPressedEvent?.Invoke(this, null); break;
                //case Key.Up: UpArrowPressedEvent?.Invoke(this, null); break;
                //case Key.Down: DownArrowPressedEvent?.Invoke(this, null); break;
                //case Key.Left: LeftArrowPressedEvent?.Invoke(this, null); break;
                //case Key.Right: RightArrowPressedEvent?.Invoke(this, null); break;
                default: return;
            }
        }

        /// <summary>
        ///     Invokes ClosingCommand.
        /// </summary>
        public void OnWindowClosing(object? sender, CancelEventArgs e)
        {
            ClosingCommand?.Execute(null);
        }

        #endregion
        #region ListboxItemsDragAndDrop

        private void OnListBoxItemMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && sender is FrameworkElement frameworkElement)
            {
                DragDrop.DoDragDrop(
                    frameworkElement,
                    new DataObject(
                        DataFormats.Serializable,
                        frameworkElement.DataContext
                    ),
                    DragDropEffects.Move
                );
            }
        }

        private void OnListBoxItemDrop(object sender, DragEventArgs e)
        {
            if (sender is not FrameworkElement element)
                return;

            TargetItem = element.DataContext; // item to drop on (sender)
            MovedItem = e.Data.GetData(DataFormats.Serializable); // item moved
        }

        private void OnListBoxItemDragOver(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
                return;
        }

        #endregion
        #region StaticHelpers

        /// <summary>
        ///     Gets all files paths from parent directory and all subdirectories.
        /// </summary>
        private static List<string> GetFiles(IEnumerable<string> data)
        {
            var files = new List<string>();

            // first files from root directory then from subdirectories
            foreach (var path in data.OrderBy(x => IsDirectory(x)))
            {
                if (IsDirectory(path))
                {
                    // gets all items from this directory and it's subdirectories
                    foreach (var file in GetFiles(Directory.GetFileSystemEntries(path)))
                        files.Add(file);
                }

                // if no directory just add files
                else
                    files.Add(path);
            }

            return files;
        }

        /// <summary>
        ///     Returns true if file in given path is a directory.
        /// </summary>
        private static bool IsDirectory(string path)
        {
            return (File.GetAttributes(path) & FileAttributes.Directory) == FileAttributes.Directory;
        }

        #endregion
    }
}