namespace WPFMediaPlayer
{
    using Microsoft.Win32;
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Controls.Primitives;
    using System.Windows.Input;
    using System.Windows.Media;
    using System.Windows.Threading;

    public partial class MainWindow : Window
    {
        string _playingStatus;

        bool _isDragging = false;

        bool _isFullScreen = false;

        double _currentPosition = 0;

        readonly MediaManager _mediaManager;

        readonly DispatcherTimer _progressTimer;

        public MainWindow()
        {
            InitializeComponent();

            Height = 127;

            var args = Environment.GetCommandLineArgs().ToList();
            args.RemoveAt(0);
            DataContext = this;

            _mediaManager = new MediaManager(WPFPlayer);

            _progressTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };

            _progressTimer.Tick += ProgressTimer_Tick;

            HandleDrops(args);

            _progressTimer.Start();

        }

        public ObservableCollection<Media> Media => MediaPlaylist.Playlist;

        void EnableVideoMode()
        {
            playlistHolder.Visibility = Visibility.Collapsed;

            WPFPlayerHolder.Visibility = Visibility.Visible;

            WPFPlayerWindow.Height = 327;

            showPlaylist.IsEnabled = false;

            videoMode.IsChecked = true;
        }

        void DisableVideoMode()
        {
            WPFPlayerWindow.Height = showPlaylist.IsChecked ? 327 : 127;

            playlistHolder.Visibility = Visibility.Visible;

            WPFPlayerHolder.Visibility = Visibility.Collapsed;

            showPlaylist.IsEnabled = true;

            videoMode.IsChecked = false;
        }

        void SwitchToFullScreenMode()
        {
            WPFPlayerHolder.Children.Remove(WPFPlayer);

            Background = Brushes.Black;

            Content = WPFPlayer;

            WindowStyle = WindowStyle.None;

            WindowState = WindowState.Maximized;

            WPFPlayer.Width = Width;
            WPFPlayer.Height = Height;

            WPFPlayer.Position = TimeSpan.FromSeconds(_currentPosition);

            _isFullScreen = true;
        }

        void SwitchToNormalMode()
        {
            Content = LayoutRoot;

            WPFPlayerHolder.Children.Add(WPFPlayer);

            Background = Brushes.White;

            WindowStyle = WindowStyle.SingleBorderWindow;

            WindowState = WindowState.Normal;

            WPFPlayer.Height = 200;
            WPFPlayer.Width = WPFPlayerHolder.Width;

            WPFPlayer.Position = _currentPosition == 0
    ? TimeSpan.FromSeconds(0)
    : TimeSpan.FromSeconds(_currentPosition);

            _isFullScreen = false;
        }

        void DeleteMedia()
        {
            if (lstPlaylist.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a media from the playlist to delete",
    "Delete Failed", MessageBoxButton.OK, MessageBoxImage.Information);

                return;
            }

            if (lstPlaylist.Items.Count > lstPlaylist.SelectedIndex)
                _mediaManager.DeleteMediaFromPlaylist(lstPlaylist.SelectedIndex);
            else
                MessageBox.Show("Out of range", "Delete failed",
                                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OpenFileDialog(bool fromPlaylist = false)
        {
            var dlgOpen = new OpenFileDialog
            {
                Filter = "All Supported Media types (mp4, mp3, avi, amr etc.)|"
        + "*.mp4;*.mp3;*.avi;*.wav;*.amr;",
                Multiselect = true
            };

            if (dlgOpen.ShowDialog() == true)
                HandleDrops(dlgOpen.FileNames.ToList(), fromPlaylist);
        }

        void ProgressTimer_Tick(object sender, EventArgs e)
        {
            if (!_isDragging && WPFPlayer.Source != null && WPFPlayer.NaturalDuration.HasTimeSpan)
            {
                sliderProgress.Value = WPFPlayer.Position.TotalSeconds;

                txtEllapsedTime.Text = TimeSpan.FromSeconds(sliderProgress.Value).ToString(@"mm\:ss");

                _currentPosition = sliderProgress.Value;
            }
        }

        void BtnPlay_Click(object sender, RoutedEventArgs e)
        {
            _playingStatus = _mediaManager.Play();

            if (_playingStatus != null)
            {
                sliderProgress.IsEnabled = true;

                btnPlay.Content = _playingStatus;
                ctxMenuPlayPause.Header = _playingStatus;

                Title = $"{_mediaManager.CurrentMedia} - WPF Media Player";

                if (!btnStop.IsEnabled && WPFPlayer.HasVideo) EnableVideoMode();

                if (_playingStatus.Equals("Pause")) btnStop.IsEnabled = true;

                return;
            }

            OpenFileDialog();
        }

        void BtnStop_Click(object sender, RoutedEventArgs e)
        {
            StopMedia();
        }

        void StopMedia()
        {
            _playingStatus = _mediaManager.Stop();

            sliderProgress.IsEnabled = false;
            btnStop.IsEnabled = false;

            btnPlay.Content = _playingStatus;
            ctxMenuPlayPause.Header = _playingStatus;

            Title = "WPF Media Player";

            if (WPFPlayer.HasVideo)
            {
                if (_isFullScreen) SwitchToNormalMode();
                DisableVideoMode();
            }
        }

        void BtnPrev_Click(object sender, RoutedEventArgs e)
        {
            _mediaManager.Prev();
        }

        void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            _mediaManager.Next();
        }

        void HandleDrops(List<string> mediaPaths, bool fromPlaylist = false)
        {
            int mediaToPlay = MediaPlaylist.Playlist.Count;

            if (mediaPaths.Count > 0)
            {
                foreach (string mediaPath in mediaPaths)
                {
                    if (System.IO.File.Exists(mediaPath))
                        MediaPlaylist.AddMedia(mediaPath);
                }

                if (lstPlaylist.Items.Count > 1)
                {
                    btnNext.IsEnabled = true;
                    btnPrev.IsEnabled = true;
                    ctxMenuNext.IsEnabled = true;
                    ctxMenuPrev.IsEnabled = true;
                }

                if (!fromPlaylist)
                {
                    _playingStatus = _mediaManager.Play(mediaToPlay);

                    btnPlay.Content = _playingStatus;
                    ctxMenuPlayPause.Header = _playingStatus;
                }
            }
        }

        void WPFPlayer_MediaOpened(object sender, RoutedEventArgs e)
        {
            var timeSpan = WPFPlayer.NaturalDuration.TimeSpan;

            sliderProgress.Maximum = timeSpan.TotalSeconds;

            sliderProgress.SmallChange = 1;
            sliderProgress.LargeChange = Math.Min(10, timeSpan.Seconds / 10);

            Title = $"{_mediaManager.CurrentMedia} - WPF Media Player";

            lstPlaylist.SelectedIndex = MediaPlaylist.ActiveIndex;

            txtEndTime.Text = TimeSpan.FromSeconds(timeSpan.TotalSeconds).ToString(@"mm\:ss");

            btnStop.IsEnabled = true;
            sliderProgress.IsEnabled = true;

            if (MediaPlaylist.Playlist.Count == 0)
            {
                btnNext.IsEnabled = false;
                btnPrev.IsEnabled = false;
                ctxMenuNext.IsEnabled = false;
                ctxMenuPrev.IsEnabled = false;
            }

            if (WPFPlayer.HasVideo)
            {
                EnableVideoMode();

                fullScreenMode.IsEnabled = true;
                ctxfullScreenMode.IsEnabled = true;

                return;
            }

            if (WPFPlayer.HasAudio)
            {
                if (_isFullScreen)
                    SwitchToNormalMode();

                DisableVideoMode();

                fullScreenMode.IsEnabled = false;
                ctxfullScreenMode.IsEnabled = false;
            }
        }

        void WPFPlayer_MediaEnded(object sender, RoutedEventArgs e)
        {
            _mediaManager.Next();

            _currentPosition = 0;
        }

        void WPFPlayer_MediaFailed(object sender, ExceptionRoutedEventArgs e)
        {
            MessageBox.Show("An error occured, couldn't play " + WPFPlayer.Source, "Media Failed",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }

        void SliderProgress_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
        }

        void SliderProgress_DragStarted(object sender, DragStartedEventArgs e)
        {
            _isDragging = true;
        }

        void SliderProgress_DragCompleted(object sender, DragCompletedEventArgs e)
        {
            _isDragging = false;

            WPFPlayer.Position = TimeSpan.FromSeconds(sliderProgress.Value);
        }

        void SliderVolume_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            int volPercent = (int)(sliderVolume.Value*100);

            txtVolPercent.Text = volPercent + "%";

            if (sliderVolume.Value == 1)
            {
                volIncrease.IsEnabled = false;

                volDecrease.IsEnabled = true;

                return;
            }

            if (sliderVolume.Value == 0.0)
            {
                volIncrease.IsEnabled = true;

                volDecrease.IsEnabled = false;

                return;
            }

            volIncrease.IsEnabled = true;
            volDecrease.IsEnabled = true;
        }

        void LstPlaylist_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lstPlaylist.Items.Count != 0 && e.ChangedButton != MouseButton.Right)
            {
                _playingStatus = _mediaManager.Play(lstPlaylist.SelectedIndex);

                btnPlay.Content = _playingStatus;
                ctxMenuPlayPause.Header = _playingStatus;
            }

            e.Handled = true;
        }

        void VolumeIncrease_Click(object sender, RoutedEventArgs e)
        {
            sliderVolume.Value += 0.05;
        }

        void VolumeDecrease_Click(object sender, RoutedEventArgs e)
        {
            sliderVolume.Value -= 0.05;
        }

        void ShowPlaylist_Checked(object sender, RoutedEventArgs e)
        {
            WPFPlayerWindow.Height = 327;
        }

        void ShowPlaylist_Unchecked(object sender, RoutedEventArgs e)
        {
            WPFPlayerWindow.Height = 127;
        }

        void AddMedia_Click(object sender, RoutedEventArgs e)
        {
            var fromPlaylist = false;
            try
            {
                var menuItem = (MenuItem)sender;
                fromPlaylist = true;
            }
            catch (InvalidCastException) { }

            OpenFileDialog(fromPlaylist);
        }

        void DeleteMedia_Click(object sender, RoutedEventArgs e)
        {
            DeleteMedia();
        }

        void LstPlaylist_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnDeleteMedia.IsEnabled = true;
        }

        void LstPlaylist_Drop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);

            HandleDrops(files.ToList(), true);

            e.Handled = true;
        }

        void StackPanel_Drop(object sender, DragEventArgs e)
        {
            var files = (string[])e.Data.GetData(DataFormats.FileDrop);

            HandleDrops(files.ToList());

            e.Handled = true;
        }

        void CtxMenuDelete_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DeleteMedia();
        }

        void LstPlaylist_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            if (lstPlaylist.Items.Count == 0)
                e.Handled = true;
        }

        void CtxMenuPlayPause_Click(object sender, RoutedEventArgs e)
        {
            Play();
        }

        private void Play()
        {
            _playingStatus = _mediaManager.Play();

            btnPlay.Content = _playingStatus;
            ctxMenuPlayPause.Header = _playingStatus;
        }

        void CtxMenuStop_Click(object sender, RoutedEventArgs e)
        {
            StopMedia();
        }

        void CtxMenuNext_Click(object sender, RoutedEventArgs e)
        {
            _mediaManager.Next();
        }

        void CtxMenuPrev_Click(object sender, RoutedEventArgs e)
        {
            _mediaManager.Prev();
        }

        void VideoMode_Checked(object sender, RoutedEventArgs e)
        {
            EnableVideoMode();
        }

        void VideoMode_Unchecked(object sender, RoutedEventArgs e)
        {
            DisableVideoMode();
        }

        void CtxMenuPlay_Click(object sender, RoutedEventArgs e)
        {
            _playingStatus = _mediaManager.Play(lstPlaylist.SelectedIndex);

            btnPlay.Content = _playingStatus;
            ctxMenuPlayPause.Header = _playingStatus;
        }

        void CtxMenuDelete_Click(object sender, RoutedEventArgs e)
        {
            _mediaManager.DeleteMediaFromPlaylist(lstPlaylist.SelectedIndex);
        }

        #region UnhandledCode
        void btnRepeatMode_Checked(object sender, RoutedEventArgs e)
        {
            btnRepeatMode.Content = "Repeat mode is on";
        }

        void btnRepeatMode_Unchecked(object sender, RoutedEventArgs e)
        {
            btnRepeatMode.Content = "Repeat mode is off";
        }
        #endregion

        void FullScreenMode_Checked(object sender, RoutedEventArgs e)
        {
            SwitchToFullScreenMode();
        }

        void FullScreenMode_Unchecked(object sender, RoutedEventArgs e)
        {
            SwitchToNormalMode();
        }

        void FullScreenMode_Click(object sender, RoutedEventArgs e)
        {
            ctxfullScreenMode.IsChecked = true;
            SwitchToFullScreenMode();
        }

        void MenuAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("WPF Media Player\nDevelopment Build\n\n " +
    "Made by Joey Muhammed.\n\n Contact: p4nd2x@gmail.com",
    "About", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        void ExitApp_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
