using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Models
{
    // ABSTRACTION: you can never write "new Person()". Only children exist.
    // ENCAPSULATION: properties are read-only (no setter) and validated on creation.
    public abstract class Person(string name, int age, StudentIdCard physicalCard)
    {
        public string Name { get; } = string.IsNullOrWhiteSpace(name) ? "Unknown" : name;
        public int Age { get; } = age < 0 ? 0 : age;

        // Every Person carries a card, so the UI never needs "is Student / is Anomaly"
        public StudentIdCard PhysicalCard { get; } = physicalCard;

        // Each child MUST define its own rule (abstraction).
        // Calling these on a Person variable runs the child's version (polymorphism).
        public abstract bool VerifyDocuments();
        public abstract string DescribeVerdict();
    }
}
