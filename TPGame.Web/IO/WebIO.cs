using System.Text;
using TPGame.IO;

namespace TPGame.Web.IO
{
    public class WebIO : IGameIO
    {
        public StringBuilder Screen { get; } = new();
        
        public int Width => 100;

        public bool WaitingForInput => pendingInput != null;

        public Theme ActiveTheme {get; private set; } = Theme.Normal;

        public Theme GetActiveTheme() => ActiveTheme;

        public event Action? Changed;
        
        private TaskCompletionSource<string>? pendingInput;
        
        public void Clear()
        {
            Screen.Clear();
            Changed?.Invoke();
        }

        public void SetTheme(Theme theme)
        {
            ActiveTheme = theme;
            Changed?.Invoke();
        }

        public void Write(string text)
        {
            Screen.Append(text);
            Changed?.Invoke();
        }

        public void Write(char text)
        {
            Screen.Append(text);
            Changed?.Invoke();
        }

        public void Write()
        {
            Screen.Append('\n');
            Changed?.Invoke();
        }

        public void Pause(int ms)
        {
            
        }

        public async Task ReadKeyAsync()
        {
            await ReadLineAsync();
        }

        public async Task<string> ReadLineAsync()
        {
            pendingInput = new TaskCompletionSource<string>();
            Changed?.Invoke();
            string line = await pendingInput.Task;
            pendingInput = null;
            Write(line + '\n');
            return line;
        }

        public void Submit(string line) => pendingInput?.TrySetResult(line);
    }
}