using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Discar_SimpleInheritance.Student;

namespace Discar_SimpleInheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Student Information System ===\n");

            // Instantiate a RegularStudent object
            RegularStudent regularStudent = new RegularStudent(
                "Alice Johnson",
                "Computer Science",
                "CS-3A"
            );

            // Instantiate an IrregularStudent object
            IrregularStudent irregularStudent = new IrregularStudent(
                "Bob Martinez",
                "Information Technology",
                15
            );

            // Display information for Regular Student
            Console.WriteLine("Regular Student Information:");
            Console.WriteLine("---------------------------");
            regularStudent.BasicInfo();
            Console.WriteLine();

            // Display information for Irregular Student
            Console.WriteLine("Irregular Student Information:");
            Console.WriteLine("------------------------------");
            irregularStudent.BasicInfo();
            Console.WriteLine();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
