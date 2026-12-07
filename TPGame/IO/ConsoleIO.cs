using System;
using System.Threading.Tasks;

namespace TPGame.IO
{
    public class ConsoleIO: IGameIO
    {
        public void Write(string text) => Console.Write(text);
        public void Write() => Console.WriteLine();
        public void Write(char text) => Console.Write(text);
        public Task<string> ReadLineAsync() => Task.FromResult(Console.ReadLine());
        public Task ReadKeyAsync() {
            Console.ReadKey();
            return Task.CompletedTask;
        }
        public void Clear() => Console.Clear();
        public void Pause(int ms) => System.Threading.Thread.Sleep(ms);
        public int Width => Console.WindowWidth;
        private Theme ActiveTheme = Theme.Normal;

        public Theme GetActiveTheme() => ActiveTheme;

        public void SetTheme(Theme theme)
        {
            switch (theme)
            {
                case Theme.Light:
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.ForegroundColor = ConsoleColor.Black;
                    ActiveTheme = Theme.Light;
                    break;
                case Theme.Dark:
                    Console.BackgroundColor = ConsoleColor.Black;
                    Console.ForegroundColor = ConsoleColor.White;
                    ActiveTheme = Theme.Dark;
                    break;
                case Theme.Title:
                    Console.BackgroundColor = ConsoleColor.DarkRed;
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    ActiveTheme = Theme.Title;
                    break;
                default:
                    Console.ResetColor();
                    ActiveTheme = Theme.Normal;
                    break;
            }
        }
    }
}