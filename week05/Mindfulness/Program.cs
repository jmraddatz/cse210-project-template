// I added a way for the user to go back to their most recent list of responses from the
// Listing Activity if the list is populated. It can be found as an extra menu item, and 
// an added function in the ListingActivity class.

using System;

class Program
{
    static void Main(string[] args)
    {
        int input = 0;
        BreathingActivity num1 = new BreathingActivity();
        ReflectingActivity num2 = new ReflectingActivity();
        ListingActivity num3 = new ListingActivity();

        while (input != 5)
        {
            Console.Clear();
            Console.WriteLine("Menu Options: ");
            Console.WriteLine(" 1. Breathing Activity");
            Console.WriteLine(" 2. Reflecting Activity");
            Console.WriteLine(" 3. Listing Activity");
            Console.WriteLine(" 4. Display list from the Listing Activity");
            Console.WriteLine(" 5. Quit");
            Console.Write("What would you like to do? ");

            input = int.Parse(Console.ReadLine());
            Console.WriteLine();

            if (input == 1)
            {
                num1.Run();
            }

            else if (input == 2)
            {
                num2.Run();
            }

            else if (input == 3)
            {
                num3.Run();
            }

            // Extra item
            else if (input == 4)
            {
                num3.DisplayUserList();
                Console.WriteLine();
            }
        }
    }
}