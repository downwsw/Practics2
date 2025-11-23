using System;

namespace Practics2
{
    class Task3
    {
        public static void Execute()
        {
            Console.WriteLine("\nTask 3");

            try
            {
                Console.WriteLine("Creating card...");
                CreditCard myCard = new CreditCard("1234567890123456", "Ivan Ivanov", "123", DateTime.Now.AddYears(1));
                Console.WriteLine("Created: " + myCard.ToString());
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            Console.WriteLine("\nTest bad number:");
            try
            {
                CreditCard badCard = new CreditCard("123", "Ivan", "123", DateTime.Now.AddYears(1));
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }

            Console.WriteLine("\nTest bad CVC:");
            try
            {
                CreditCard badCvc = new CreditCard("1234567890123456", "Ivan", "12", DateTime.Now.AddYears(1));
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }
    }
}
