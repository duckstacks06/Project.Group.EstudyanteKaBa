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
        public static Dictionary<string, string> SystemDatabase { get; set; } = new();

        // Track the structural states for the active game session
        public static Person CurrentVisitor { get; set; } = null!;
        public static int Score { get; set; } = 0;
        public static int Mistakes { get; set; } = 0;

        private static readonly string[] Names = { "Juan", "Maria", "Pedro", "Kiko", "Luningning" };
        private static readonly string[] Majors = { "BSCS", "BSIT", "BSA", "BSEE" };

        public static void ProgressToNextVisitor()
        {
            string name = Names[_random.Next(Names.Length)];
            int age = _random.Next(18, 25);
            string major = Majors[_random.Next(Majors.Length)];
            string correctId = _random.Next(100000, 999999).ToString();

            SystemDatabase[name] = correctId;

            // 80% Students, 20% Anomalies
            if (_random.Next(1, 101) <= 80)
            {
                CurrentVisitor = StudentFactory.CreateStudent(name, age, correctId, major);
            }
            else
            {
                CurrentVisitor = AnomalyFactory.CreateIdMismatchAnomaly(name, age, correctId, major);
            }
        }
    }
}
