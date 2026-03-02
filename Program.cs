using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<string, int> waitlist = new Dictionary<string, int>();

        Console.WriteLine("Welcome to the Enhanced Reservation System");

        while (true)
        {
            Console.WriteLine("\n1. add a person and party size");
            Console.WriteLine("3. remove a person by name");
            Console.WriteLine("Any other key to exit");
            Console.Write("Please choose: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Customer name to add:");
                string name = Console.ReadLine();

                if (waitlist.ContainsKey(name))
                {
                    Console.WriteLine("Error: Name is already on the waitlist.");
                }
                else
                {
                    Console.Write("Enter party size:");
                    int size = int.Parse(Console.ReadLine());
                    waitlist.Add(name, size);
                }
            }
            else if (choice == "3")
            {
                Console.Write("Customer name to remove:");
                string name = Console.ReadLine();

                if (waitlist.Remove(name))
                {
                    Console.WriteLine($"{name} has been removed.");
                }
                else
                {
                    Console.WriteLine("Customer not found.");
                }
            }
            else
            {
                Console.WriteLine("Invalid choice. Exit.");
                break;
            }

            Console.WriteLine("\nThe updated waitlist:");

            foreach (KeyValuePair<string, int> entry in waitlist)
            {
                Console.WriteLine($"Customer: {entry.Key} | Party Size: {entry.Value}");
            }
        }
    }
}