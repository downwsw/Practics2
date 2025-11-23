using System;

namespace Practics2
{
    class Task1
    {
        public static void Execute()
        {
            Console.WriteLine("Task 1");
            Console.Write("Enter number: ");
            string str = Console.ReadLine();

            try
            {
                int num = int.Parse(str);
                Console.WriteLine("Number is: " + num);
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Not a number!");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: Number is too big!");
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }
    }
}
