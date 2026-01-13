using System;
using System.Collections.Generic;
using System.Text;

namespace Mission2App
{
    internal class DiceSimulator
    {
        public int[] SimulateRolls(int numRolls)
        {
            int[] counts = new int[11];
            Random random = new Random();


            for (int i = 0; i < numRolls; i++)
            {
                int die1 = random.Next(1, 7);
                int die2 = random.Next(1, 7);
                int dieSum = die1 + die2;

                counts[dieSum - 2]++;
            }
            return counts;
        }
     }
}
