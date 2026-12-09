using EstudyanteKaBa.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Factories
{
    public static class AnomalyFactory
    {
        // THE MENU of anomaly types.
        private static readonly List<Func<string, int, StudentRecord, Anomaly>> _creators = new()
        {
            CreateIdMismatch,
            CreateWrongMajor,
            CreateExpiredCard,
            CreateAgeMismatch, // Add new anomaly types here
        };

        public static Anomaly CreateRandomAnomaly(string name, int age, StudentRecord record)
        {
            var create = _creators[GameData.Rng.Next(_creators.Count)];
            return create(name, age, record);
        }

        // Each method prints a card with ONE flaw.

        private static Anomaly CreateIdMismatch(string name, int age, StudentRecord record)
        {
            string badId;

            if (GameData.Rng.Next(2) == 0)
            {
                // Option A: Different ID number altogether
                badId = GameData.NewIdNumber();
                while (badId == record.IdNumber)
                    badId = GameData.NewIdNumber();
            }
            else
            {
                // Option B: Edited from the real ID (fewer chars, letters instead of digits, or extra digits)
                List<char> chars = record.IdNumber.ToList();
                int editMode = GameData.Rng.Next(3);

                switch (editMode)
                {
                    case 0:
                        int removeCount = Math.Min(GameData.Rng.Next(1, 3), Math.Max(0, chars.Count - 1));
                        for (int i = 0; i < removeCount; i++)
                        {
                            chars.RemoveAt(GameData.Rng.Next(chars.Count));
                        }
                        break;

                    case 1:
                        var digitIndices = Enumerable.Range(0, chars.Count)
                            .Where(i => char.IsDigit(chars[i]))
                            .OrderBy(_ => GameData.Rng.Next())
                            .Take(GameData.Rng.Next(1, 3))
                            .ToList();

                        if (digitIndices.Count > 0)
                        {
                            foreach (int pos in digitIndices)
                            {
                                chars[pos] = (char)('A' + GameData.Rng.Next(26));
                            }
                        }
                        else if (chars.Count > 0)
                        {
                            int pos = GameData.Rng.Next(chars.Count);
                            chars[pos] = (char)('A' + GameData.Rng.Next(26));
                        }
                        break;

                    default:
                        int addCount = GameData.Rng.Next(1, 3);
                        for (int i = 0; i < addCount; i++)
                        {
                            char extraDigit = (char)('0' + GameData.Rng.Next(10));
                            chars.Insert(GameData.Rng.Next(chars.Count + 1), extraDigit);
                        }
                        break;
                }

                badId = new string(chars.ToArray());

                if (string.IsNullOrEmpty(badId) || badId == record.IdNumber)
                {
                    badId = GameData.NewIdNumber();
                    while (badId == record.IdNumber)
                        badId = GameData.NewIdNumber();
                }
            }

            var card = new StudentIdCard(badId, record.Major, GameData.ValidExpiryYear());
            return new IdMismatchAnomaly(name, age, card);
        }

        private static Anomaly CreateWrongMajor(string name, int age, StudentRecord record)
        {
            string wrongMajor = GameData.Pick(GameData.Majors.Where(m => m != record.Major).ToList());

            var card = new StudentIdCard(record.IdNumber, wrongMajor, GameData.ValidExpiryYear());
            return new WrongMajorAnomaly(name, age, card);
        }

        private static Anomaly CreateExpiredCard(string name, int age, StudentRecord record)
        {
            var card = new StudentIdCard(record.IdNumber, record.Major, GameData.ExpiredYear());
            return new ExpiredCardAnomaly(name, age, card);
        }

        private static Anomaly CreateAgeMismatch(string name, int age, StudentRecord record)
        {
            // Shown age differs from the registry age. Everything else stays valid.
            int fakeAge;
            do
            {
                fakeAge = GameData.Rng.Next(16, 31);
            } while (fakeAge == record.Age);

            var card = new StudentIdCard(record.IdNumber, record.Major, GameData.ValidExpiryYear());
            return new AgeMismatchAnomaly(name, fakeAge, card);
        }
    }
}