using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Discar_SimpleInheritance
{
    public class Student //Base class
    {
        //Neo Discar
        // IT301
        //EXER#6:Simple Inheritance
        public string Name { get; set; }
        public string Program { get; set; }

        public Student(string name, string program)
        {
            Name = name;
            Program = program;
        }

        public virtual void BasicInfo()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Program: {Program}");
        }
        public class RegularStudent : Student
        {
            public string Section { get; set; }

            public RegularStudent(string name, string program, string section) : base(name, program)
            {
                Section = section;
            }

            public void SectionEnrolled()
            {
                Console.WriteLine($"Section: {Section}");
            }

            public override void BasicInfo()
            {
                base.BasicInfo();
                SectionEnrolled();
            }
        }

        // Derived class for Irregular Students
        public class IrregularStudent : Student
        {
            public int UnitsEnrolled { get; set; }

            public IrregularStudent(string name, string program, int unitsEnrolled) : base(name, program)
            {
                UnitsEnrolled = unitsEnrolled;
            }

            public void EnrolledSemUnits()
            {
                Console.WriteLine($"Units Enrolled: {UnitsEnrolled}");
            }

            public override void BasicInfo()
            {
                base.BasicInfo();
                EnrolledSemUnits();
            }
        }
    }
}
