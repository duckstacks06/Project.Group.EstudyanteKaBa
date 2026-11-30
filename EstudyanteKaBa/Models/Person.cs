using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Models
{
    public abstract class Person(string name, int age)
    {
        // Encapsulation: A primary constructor on an abstract class
        // protects the data as the class itself can't be instantiated
        public string Name { get; set; } = name;
        public int Age { get; set; } = age;

        // Polymorphism is applied here: The derived class must
        // define their own rule
        public abstract bool VerifyDocuments();
    }
}
