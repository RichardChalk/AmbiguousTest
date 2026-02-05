using DeletEMe.Draw;
using DeletEMe.End;
using MyGameApp.Draw;
using MyGameApp.Input;

namespace DeletEMe
{
    public class App
    {
        public void RunProgram()
        {
            while (true)
            {
                Console.Clear();
                var drawMenues = new DrawMenues();
                drawMenues.DrawMenu();

                var getUserInput = new UserInput().GetUserInput();
                if (getUserInput == "1")
                {
                    // Static class, so no need to create an instance
                    // Hmmm... varför behöver jag skriver Game.Game?
                    // Ambiguous! Not good!
                    Game.Game.StartGame();
                }
                else if (getUserInput == "2")
                {
                    var showRules = new DrawRules();
                    showRules.ShowRules();
                }
                else if (getUserInput == "9")
                {
                    var endOfPrgramme = new EndOfProgramme();
                    endOfPrgramme.EndProgramme();
                    break;
                }
            }
        }
    }
}
