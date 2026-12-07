using System.Threading.Tasks;
using TPGame.Handlers;

namespace TPGame
{
    public class Start
    {
        public static async Task Main()
        {
            await CommandHandler.StartGame();
        }
    }
}
