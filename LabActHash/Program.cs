using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabActHash
{
    using System;
    using System.Collections;

    class Program
    {
        static void Main()
        {
            Hashtable students = new Hashtable();

            students.Add(101, new string[] { "Jose Marie Chou", "Solano", "N/A" });
            students.Add(102, new string[] { "Marites Alcantara", "Bayombong", "09273744546" });
            students.Add(103, new string[] { "Pepito Montalban", "Aritao", "09184476548" });

            bool repeat = true;   // ⚠️ Instead of string again

            Console.WriteLine("Welcome to my HASHTABLE Program");

            do
            {
                Console.WriteLine("\nHere are the available records:");
                Console.WriteLine("101\n102\n103");

                Console.Write("\nEnter look up id: ");
                int id;
                while (!int.TryParse(Console.ReadLine(), out id))
                {
                    Console.Write("Invalid input. Enter a valid Student ID: ");
                }

                Console.WriteLine();

                switch (id)
                {
                    case 101:
                    case 102:
                    case 103:
                        string[] info = (string[])students[id];
                        Console.WriteLine("Here is the detailed information:");
                        Console.WriteLine($"Student ID:\t{id}");
                        Console.WriteLine($"Name:\t\t{info[0]}");
                        Console.WriteLine($"Address:\t{info[1]}");
                        Console.WriteLine($"Contact no:\t{info[2]}");
                        break;

                    default:
                        Console.WriteLine("Record is not existing!");
                        break;
                }

                Console.Write("\nWould you like to search another record? [Y/N]: ");
                char ans = char.ToUpper(Console.ReadKey().KeyChar);  // no string used
                Console.WriteLine();

                repeat = (ans == 'Y');

            } while (repeat);

            Console.WriteLine("Program Ended.");
        }
    }
}