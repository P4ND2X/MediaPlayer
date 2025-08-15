namespace WPFMediaPlayer
{
    using System.IO;
    using System.Linq;
    using System.Collections.ObjectModel;

    public static class MediaPlaylist
    {
        public static ObservableCollection<Media> Playlist { get; } = new ObservableCollection<Media>();

        public static int ActiveIndex { get; set; }

        public static void AddMedia(string path)
        {
            if (File.Exists(path))
            {
                var title = Path.GetFileNameWithoutExtension(path);

                var media = (new Media(title, path));

                if (Playlist.SingleOrDefault(m => m.Path == path) == null)
                {
                    Playlist.Add(media);
                }
            }
        }

        public static void DeleteMedia(int indexOfMedia)
        {
            if (Playlist.Count > indexOfMedia)
                Playlist.RemoveAt(indexOfMedia);
        }

    }
}
