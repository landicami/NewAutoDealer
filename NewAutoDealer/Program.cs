namespace NewAutoDealer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, What is you name?");
            string name = Console.ReadLine();
            Console.WriteLine($"Welcome to the New Auto Dealer, {name}! How old are you?");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("You are " + age + " years old.");
        }
    }
}
