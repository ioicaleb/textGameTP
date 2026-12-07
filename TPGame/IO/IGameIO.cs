namespace TPGame.IO
{
    public enum Theme
    {
        Normal,
        Light,
        Dark,
        Title
    }

    public interface IGameIO
    {
        void Write(string text);

        void Write(char text);

        void Write();

        string ReadLine();

        void ReadKey();

        void Clear();

        void SetTheme(Theme theme);

        Theme GetActiveTheme();

        void Pause(int ms);

        int Width { get; }
    }
}