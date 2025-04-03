using Microsoft.Win32;
using PiggyAudioPlayer.Core.Extensions;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PiggyAudioPlayer.Wpf.Controls
{
    /// <summary>
    /// Interaction logic for Playlist.xaml
    /// </summary>
    public partial class Playlist : UserControl
    {
        #region PrivateFields



        #endregion
        #region Commands

        public ICommand UserControlLoadedCommand
        {
            get { return (ICommand)GetValue(UserControlLoadedCommandProperty); }
            set { SetValue(UserControlLoadedCommandProperty, value); }
        }
        public static readonly DependencyProperty UserControlLoadedCommandProperty =
            DependencyProperty.Register("UserControlLoadedCommand", typeof(ICommand), typeof(Playlist), new PropertyMetadata(null));

        public ICommand ClosingCommand
        {
            get { return (ICommand)GetValue(ClosingCommandProperty); }
            set { SetValue(ClosingCommandProperty, value); }
        }
        public static readonly DependencyProperty ClosingCommandProperty =
            DependencyProperty.Register("ClosingCommand", typeof(ICommand), typeof(Playlist), new PropertyMetadata(null));

        public ICommand ClearPlaylistCommand
        {
            get { return (ICommand)GetValue(ClearPlaylistCommandProperty); }
            set { SetValue(ClearPlaylistCommandProperty, value); }
        }
        public static readonly DependencyProperty ClearPlaylistCommandProperty =
            DependencyProperty.Register("ClearPlaylistCommand", typeof(ICommand), typeof(Playlist), new PropertyMetadata(null));

        public ICommand FilesDropCommand
        {
            get { return (ICommand)GetValue(FilesDropCommandProperty); }
            set { SetValue(FilesDropCommandProperty, value); }
        }
        public static readonly DependencyProperty FilesDropCommandProperty =
            DependencyProperty.Register("FilesDropCommand", typeof(ICommand), typeof(Playlist), new PropertyMetadata(null));

        #endregion
        #region DependencyProperties

        public object DoubleClickedItem
        {
            get { return GetValue(DoubleClickedItemProperty); }
            set { SetValue(DoubleClickedItemProperty, value); }
        }
        public static readonly DependencyProperty DoubleClickedItemProperty =
            DependencyProperty.Register(
                "DoubleClickedItem",
                typeof(object),
                typeof(Playlist),
                new PropertyMetadata(null)
            );

        //public IEnumerable<string> IncomingFiles
        //{
        //    get { return (IEnumerable<string>)GetValue(IncomingFilesProperty); }
        //    set
        //    {
        //        SetValue(IncomingFilesProperty, value);
        //        FilesDropCommand?.Execute(null);
        //    }
        //}
        //public static readonly DependencyProperty IncomingFilesProperty =
        //    DependencyProperty.Register(
        //        "IncomingFiles",
        //        typeof(IEnumerable<string>),
        //        typeof(Playlist),
        //        new FrameworkPropertyMetadata(null)
        //    );

        public object MovedItem
        {
            get { return GetValue(MovedItemProperty); }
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
            get { return GetValue(TargetItemProperty); }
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
                //AddItemsToPlaylist(dialog.FileNames);
            }
        }

        /// <summary>
        ///     Gets all files paths asynchronously. 
        /// </summary>
        /// <returns></returns>
        //private async Task AddItemsToPlaylistAsync(IEnumerable<string> files)
        //{
        //    var data = await Task.Run(() => GetFiles(files));
        //    AddItemsToPlaylist(data);
        //}

        /// <summary>
        ///     Sets IncomingFiles property.
        /// </summary>
        //private void AddItemsToPlaylist(IEnumerable<string> files)
        //{
        //    IncomingFiles = files.Where(x => _extensions.Contains(Path.GetExtension(x)));
        //}

        #endregion
        #region MainWindowEventsHandlers

        /// <summary>
        ///     Drag and drop handling. Sets IncomingFiles from drop data.
        /// </summary>
        public void OnWindowDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
                return;

            FilesDropCommand?.Execute(e.Data.GetData(DataFormats.FileDrop));
            //AddItemsToPlaylistAsync((IEnumerable<string>)e.Data.GetData(DataFormats.FileDrop)).Await();
        }

        /// <summary>
        ///     Reactions for key presses.
        /// </summary>
        public void OnWindowKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Delete: removeItemsButton.Command?.Execute(playlistListbox.SelectedItems); break;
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
        #region ListboxItemsMovingDragAndDrop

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
            MovedItem = e.Data.GetData(DataFormats.Serializable); // item that was draged and moved
        }

        private void OnListBoxItemDragOver(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
                return;
        }

        #endregion
    }
}