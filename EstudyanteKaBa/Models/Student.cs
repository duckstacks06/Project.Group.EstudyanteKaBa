using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Models
{
    // INHERITANCE: gets Name, Age and PhysicalCard from Person
    public class Student(string name, int age, StudentIdCard physicalCard)
        : Person(name, age, physicalCard)
    {
        public override bool VerifyDocuments() => true;

        public override string DescribeVerdict() => "All documents were valid.";
    }
}
