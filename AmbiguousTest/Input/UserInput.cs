namespace MyGameApp.Input
{
    public class UserInput
    {
        public string GetUserInput()
        {
            Console.WriteLine("Please enter your choice:");
            string input = Console.ReadLine();
            return input;
        }
    }
}
