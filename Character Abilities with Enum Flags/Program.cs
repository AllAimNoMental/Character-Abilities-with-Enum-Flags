public class Program
{
    [Flags]
    public enum Abilities
    {
        None = 0,
Jump = 1,
Run = 2,
Swim = 4,
Fly = 8,
Invisible = 16
    }

    static void Main()
    {
        Abilities player1 = Abilities.Jump | Abilities.Run | Abilities.Fly;
        Console.WriteLine("Player abilities:");
        Console.WriteLine(player1);


        Console.WriteLine("Can fly?");
        if (player1.HasFlag(Abilities.Fly))
        {
            Console.WriteLine("yes");
        }
        else
        {
            Console.WriteLine("No");
        }

        Console.WriteLine("Can swim?");
        if (player1.HasFlag(Abilities.Swim))
        {
            Console.WriteLine("yes");
        }
        else
        {
            Console.WriteLine("No");
        }
        Console.WriteLine("Is invisible?");

        if (player1.HasFlag(Abilities.Invisible))
        {
            Console.WriteLine("Yes");
        }
        else
        {
            Console.WriteLine("No");
        }


    }
}