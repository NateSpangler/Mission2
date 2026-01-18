// See https://aka.ms/new-console-template for more information
using ConsoleApp1;

internal class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the dice throwing simulator!");
        Console.WriteLine("How many dice rolls would you like to simulate? ");
        int dicerolls = int.Parse(Console.ReadLine());
        DiceRoller dc = new DiceRoller();
        int[] counts = dc.RollDice(dicerolls);
        
        Console.WriteLine();
        Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
        Console.WriteLine($"Total number of rolls = {dicerolls}.");
        Console.WriteLine();
        
        for (int sum = 2; sum <= 12; sum++)
        {
            // count how many times that sum happened
            int count = counts[sum];

            // percent rounded to nearest whole number (so we can print whole *s)
            int percent = (int)Math.Round((count / (double)dicerolls) * 100);

            Console.Write($"{sum}: ");
            Console.WriteLine(new string('*', percent));
        }

        Console.WriteLine();
        Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
    }
}