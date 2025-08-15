namespace WPFMediaPlayer
{
    using System;
    using System.Windows.Controls;
    using static WPFMediaPlayer.MediaPlaylist;

    public class MediaManager
    {
        bool _isPaused = false;

        bool _isPlaying = false;

        readonly MediaElement _WPFPlayer;

        public string CurrentMedia { get; private set; }

        public MediaManager(MediaElement WPFPlayer)
        {
            _WPFPlayer = WPFPlayer;
        }

        public void AddMedia(string[] mediaPaths)
        {
            foreach (string mediaPath in mediaPaths)
            {
                MediaPlaylist.AddMedia(mediaPath);
            }
        }

        public string Play(int mediaIndex = -1)
        {
            if (mediaIndex != -1)
            {
                ActiveIndex = mediaIndex;

                Stop();

                if (ActiveIndex > MediaPlaylist.Playlist.Count)
                {
                    ActiveIndex--;
                }
            }

            if (_isPlaying)
            {
                Pause();
                return "Play";
            }

            if (!_isPaused && MediaPlaylist.Playlist.Count == 0)
                return null;
            if (!_isPaused && MediaPlaylist.Playlist.Count > ActiveIndex)
            {
                Media mediaToPlay = MediaPlaylist.Playlist[ActiveIndex];
                _WPFPlayer.Source = new Uri(mediaToPlay.Path);
                CurrentMedia = mediaToPlay.Title;
            }

            _WPFPlayer.Play();

            _isPaused = false;

            _isPlaying = true;

            return "Pause";
        }

        public void Pause()
        {
            _WPFPlayer.Pause();

            _isPaused = true;

            _isPlaying = false;
        }

        public string Stop()
        {
            _WPFPlayer.Stop();

            _isPlaying = false;
            _isPaused = false;

            return "Play";
        }

        public void Next()
        {
            Stop();

            ActiveIndex++;

            if (ActiveIndex >= MediaPlaylist.Playlist.Count)
            {
                ActiveIndex = 0;
            }

            Play();
        }

        public void Prev()
        {
            Stop();

            ActiveIndex--;

            if (ActiveIndex < 0)
            {
                ActiveIndex = MediaPlaylist.Playlist.Count - 1;
            }

            Play();
        }

        public void DeleteMediaFromPlaylist(int indexOfMedia)
        {
            DeleteMedia(indexOfMedia);
        }

        public void SearchMediaFromPlaylist(string query)
        {
            throw new NotImplementedException("Not implmeneted method");
        }
    }
}
