using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Models
{
    public class Student(string name, int age, StudentIdCard physicalCard)
        : Person(name, age)
    {
        // Composition: The Student "Has-A" physical ID card
        public StudentIdCard PhysicalCard { get; set; } = physicalCard;

        /// Polymorphism: Regular students are inherently valid.
        public override bool VerifyDocuments()
        {
            return true;
        }
    }
}
