using EstudyanteKaBa.Factories;
using EstudyanteKaBa.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Services
{
    public static class GameManager
    {
        private static readonly Random _random = new();

        // Secure ledger sitting safely on the player's desk database
        public static Dictionary<string, string> SystemDatabase { get; set; } = new();

        private static readonly string[] Names = { "Juan", "Maria", "Pedro", "Kiko", "Luningning" };
        private static readonly string[] Majors = { "BSCS", "BSIT", "BSA", "BSEE" };

        public static Person SpawnNextVisitor()
        {
            // 1. Generate base parameters
            string name = Names[_random.Next(Names.Length)];
            int age = _random.Next(18, 25);
            string major = Majors[_random.Next(Majors.Length)];
            string correctId = _random.Next(100000, 999999).ToString();

            // 2. Lock the expected ID into the secure desk database system
            SystemDatabase[name] = correctId;

            // 3. Roll a 50/50 chance to test both Student and Anomaly evenly
            if (_random.Next(1, 101) <= 50)
            {
                return StudentFactory.CreateStudent(name, age, correctId, major);
            }
            else
            {
                return AnomalyFactory.CreateIdMismatchAnomaly(name, age, correctId, major);
            }
        }
    }
}
