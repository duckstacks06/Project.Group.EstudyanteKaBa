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
        // Prints a card that matches the registry exactly
        public static Student CreateStudent(string name, int age, StudentRecord record)
        {
            var card = new StudentIdCard(record.IdNumber, record.Major, GameData.ValidExpiryYear());
            return new Student(name, age, card);
        }
    }
}
