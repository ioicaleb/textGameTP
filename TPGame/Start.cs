using TPGame.Handlers;

namespace TPGame
{
    public class Start
    {
        public static void Main()
        {
            GameState GameState = new();
            GameState.StartGame();
        }
    }
}
