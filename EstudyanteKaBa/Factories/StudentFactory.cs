using EstudyanteKaBa.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Factories
{
    public static class StudentFactory
    {
        /// Instantiates a clean StudentIdCard blueprint and attaches it to a valid Student.
        public static Student CreateStudent(string name, int age, string accurateId, string major)
        {
            // Print a blueprint with accurate data matching the ledger
            StudentIdCard accurateCard = new StudentIdCard(accurateId, major);

            // Hand the printed card to a brand new Student instance
            return new Student(name, age, accurateCard);
        }
    }
}
