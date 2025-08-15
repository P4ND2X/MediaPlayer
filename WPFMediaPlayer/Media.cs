namespace WPFMediaPlayer
{
    public class Media
    {
        public string Title { get; }

        public string Path { get; }

        public Media(string title, string path)
        {
            Title = title;
            Path = path;
        }

        public override string ToString() => Title;
    }
}
