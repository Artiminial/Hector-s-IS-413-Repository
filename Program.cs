using System; 
using Mission2App;



namespace Mission2App {

    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Welcome To the dice throwing simulator!");
            Console.WriteLine();
            Console.Write("How Many Dice Rolls Would you like to simulate?");


            string input = Console.ReadLine();
            int numRolls;

            while (!int.TryParse(input, out numRolls) || numRolls <= 0)
            {
                Console.Write("Please enter a positive whole number: ");
                input = Console.ReadLine();
            }


            DiceSimulator simulator = new DiceSimulator();
            int[] results = simulator.SimulateRolls(numRolls);

            Console.WriteLine();
            Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine($"Total number of rolls = {numRolls}.");
            Console.WriteLine();

            for (int sum = 2; sum <= 12; sum++)
            {
                int count = results[sum - 2];
                double percentage = (double)count * 100 / numRolls;


                int stars = (int)Math.Round(percentage);



                Console.Write($"{sum}: ");
                Console.WriteLine(new string('*', stars));
            }
            Console.WriteLine();
            Console.WriteLine("Thank you for using the Dice Throwing Simulator. Goodbye!");

        }
    }
}