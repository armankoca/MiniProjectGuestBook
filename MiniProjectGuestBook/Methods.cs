using System;
using System.Collections.Generic;
using System.Text;

namespace MiniProjectGuestBook
{
    public class Methods
    {
        public static Dictionary<string, int> GetGuestList()
        {
            Dictionary<string, int> guestList = new Dictionary<string, int>();
            string input;
            do
            {
                Console.Write("Enter your name (or type 'exit' to finish): ");
                input = Console.ReadLine();
                if (input.ToLower() != "exit")
                {
                    Console.Write("How many guests are you bringing? ");
                    if (int.TryParse(Console.ReadLine(), out int guestCount))
                    {
                        guestList[input] = guestCount;
                    }
                    else
                    {
                        Console.WriteLine("Please enter a valid number for guests.");
                    }
                }
            } while (input.ToLower() != "exit");
            return guestList;
        }

        public static void PrintGuestList(Dictionary<string, int> guestList)
        {
            int totalGuests = 0;
            Console.WriteLine("\nGuest List:");
            foreach (var guest in guestList)
            {
                Console.WriteLine($"{guest.Key} is bringing {guest.Value} guests.");
                totalGuests += guest.Value;
            }
            Console.WriteLine($"Total guests: {totalGuests}");
        }
    }
}
