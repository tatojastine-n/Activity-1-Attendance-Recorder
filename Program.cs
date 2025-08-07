using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Attendance_Recorder
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> studentNames = new List<string>();
            string input;

            Console.WriteLine("Enter student names (type 'done' to finish):");

            while (true)
            {
                Console.Write("Name: ");
                input = Console.ReadLine();

                if (input.ToLower() == "done")
                {
                    break; // Exit the loop if the user types "done"
                }

                studentNames.Add(input); // Add the name to the list
            }

            int countStartsWithA = 0;

            Console.WriteLine("\nStudent Names in Uppercase:");

            foreach (string name in studentNames)
            {
                string upperName = name.ToUpper();
                Console.WriteLine(upperName);

                if (upperName.StartsWith("A"))
                {
                    countStartsWithA++;
                }
            }
            Console.WriteLine($"\nNumber of names starting with 'A': {countStartsWithA}");
        }
    }
}
