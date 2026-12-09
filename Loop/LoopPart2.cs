using System;
using System.Collections.Generic;
using System.Text;

namespace Loop
{
    public class LoopPart2
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Try clicking the Run button.");

            //Problem 1-Forward with step size
            for (int i = 7; i <= 49; i+=7)
            {
                Console.WriteLine(i);
            }
            //Problem 2 Backward with step size
            for (int i = 40; i >= 8; i-=8)
            {
                Console.Write(" Backward with step size ");
                Console.WriteLine(i);
            }
            //Problem 3 — Backward crossing zero
            for(int i = 10; i >= -10; i-=5)
            {
                Console.WriteLine(i);
            }
            //Problem 4 — Dynamic Forward Loop
            int start = 15;
            int end = 21;
            for(int i = start; i <= end; i++)
            {
                Console.WriteLine(i);
            }
            //
            int start1 = 35;
            int end1 = 28;
             for(int i= start1; i >= end1; i--)
            {
                Console.WriteLine(i);
            }
        }
    }
}
