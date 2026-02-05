namespace MyGameApp.Draw
{
    public class DrawRules
    {
        public void ShowRules()
        {
            Console.Clear();
            Console.WriteLine("Game Rules:");
            Console.WriteLine("1. Rule one: Do this.");
            Console.WriteLine("2. Rule two: Don't do that.");
            Console.WriteLine("3. Rule three: Have fun!");

            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }
    }
}
