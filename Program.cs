using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_5._3._2
{
    internal class Program
    {
        public int StairCase(  int n )
        {

            if (n == 1) return 1; // showing only one way to climb 
            if (n == 2) return 2; // showing there are two ways to climb

            // something to store the previous calculation 

            int[] steps = new int[n + 1];

            steps[1] = 1; // predefined how to get to step 1
            steps[2] = 2; // predefined how to get to step 2 


            // now we start loop from n= 3+ 


            for ( int i = 3; i<= n; i++)
            {

                // to get to step n, the program will building it up from step 1 and 2 

                steps[i] = steps[i - 1] + steps[i - 2];



            }

            return steps[n]; 
                                          
            

            // if n = 2 => 2 ways, which are 1 + 1 or 2 

            // we have to set the condition that step are only 1 step or 2 steps at a time toward the total 

            // create a loop to go through each loop 


        }
        static void Main()
        {
            Console.Write("Enter number of steps (n): ");
            int n = int.Parse(Console.ReadLine());

            // Create an instance of Program to call the non-static method
            Program p = new Program();
            int result = p.StairCase(n);

            Console.WriteLine($"\nTotal distinct ways to climb {n} steps: {result}");
        }
    }
}







// you can climb either 1 or 2 steps despite the n.  
