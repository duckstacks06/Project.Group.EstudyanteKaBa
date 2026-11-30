using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Models
{
    public abstract class Person(string name, int age)
    {
        // Encapsulation: Using properties to protect the data
        public string Name { get; set; } = name;
        public int Age { get; set; } = age;

        public abstract bool VerifyDocuments();
    }
}
