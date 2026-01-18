namespace ConsoleApp1;

public class DiceRoller
{
    public int[] RollDice(int dicerolls)
    {
        // Make it size 13 so we have indexes 0-12 
        int[] counts = new int[13];
        Random rng = new Random();
        
        for (int i = 0; i < dicerolls; i++)
        {
            int dice1 = rng.Next(1, 7);
            int dice2 = rng.Next(1, 7);
            int sum = dice1 + dice2;
            counts[sum]++;
        }

        return counts;
    }
}