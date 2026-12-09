using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Factories
{
    // Shared data and helpers for all factories. Change the name pools HERE only.
    public static class GameData
    {
        public static readonly string[] Names = { "Ansherine", "Cea", "Christian", "Franco", "Gabrielle", "Jasfer", "Jorel", "Kenn", "Maria", "Matt" };
        public static readonly string[] Majors = { "BSCS", "BSIT", "BSA", "BSEE" };

        public static readonly Random Rng = new();

        public static int CurrentYear => DateTime.Now.Year;

        public static T Pick<T>(IReadOnlyList<T> items) => items[Rng.Next(items.Count)];

        public static string NewIdNumber() => Rng.Next(100000, 999999).ToString();

        public static int ValidExpiryYear() => CurrentYear + Rng.Next(1, 6);
        public static int ExpiredYear() => CurrentYear - Rng.Next(1, 5);
    }
}
