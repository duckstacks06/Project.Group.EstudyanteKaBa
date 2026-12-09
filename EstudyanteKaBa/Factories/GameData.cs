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

        private static readonly Queue<string> _nameBag = new();
        private static string? _lastPickedName;

        public static int CurrentYear => DateTime.Now.Year;

        public static T Pick<T>(IReadOnlyList<T> items) => items[Rng.Next(items.Count)];

        public static string PickNextName()
        {
            if (Names.Length == 0)
                return string.Empty;

            if (Names.Length == 1)
                return Names[0];

            if (_nameBag.Count == 0)
            {
                List<string> shuffled = Names.OrderBy(_ => Rng.Next()).ToList();

                // Avoid picking the exact same student right after a deck reshuffle
                if (shuffled[0] == _lastPickedName)
                {
                    (shuffled[0], shuffled[1]) = (shuffled[1], shuffled[0]);
                }

                foreach (string name in shuffled)
                {
                    _nameBag.Enqueue(name);
                }
            }

            _lastPickedName = _nameBag.Dequeue();
            return _lastPickedName;
        }

        public static void ResetNameRotation()
        {
            _nameBag.Clear();
            _lastPickedName = null;
        }

        public static string NewIdNumber() => Rng.Next(100000, 999999).ToString();

        public static int ValidExpiryYear() => CurrentYear + Rng.Next(1, 6);
        public static int ExpiredYear() => CurrentYear - Rng.Next(1, 5);
    }
}
