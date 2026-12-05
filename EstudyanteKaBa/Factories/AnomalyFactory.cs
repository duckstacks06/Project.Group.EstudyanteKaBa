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

        // THE MENU of anomaly types. To add a new one, add ONE line here.
        private static readonly List<Func<string, int, StudentRecord, Anomaly>> _creators = new()
        {
            CreateIdMismatch,
            CreateWrongMajor,
            CreateExpiredCard,
            CreateInvalidIdFormat,
            CreateAgeMismatch,
        };

        public static Anomaly CreateRandomAnomaly(string name, int age, StudentRecord record)
        {
            var create = _creators[GameData.Rng.Next(_creators.Count)];
            return create(name, age, record);
        }

        // Each method prints a card with exactly ONE visible flaw.

        private static Anomaly CreateIdMismatch(string name, int age, StudentRecord record)
        {
            string forgedId = GameData.NewIdNumber();
            while (forgedId == record.IdNumber)
                forgedId = GameData.NewIdNumber();

            var card = new StudentIdCard(forgedId, record.Major, GameData.ValidExpiryYear());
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

        private static Anomaly CreateInvalidIdFormat(string name, int age, StudentRecord record)
        {
            // The forged ID is built FROM the real one, so it looks almost right but is always different:
            //   0 = 1-2 digits missing        (shorter ID)
            //   1 = 1-2 digits become letters (same length, but not all digits)
            //   2 = 1-2 extra digits added    (longer ID)
            List<char> chars = record.IdNumber.ToList();

            switch (GameData.Rng.Next(3))
            {
                case 0:
                    for (int i = GameData.Rng.Next(1, 3); i > 0; i--)
                        chars.RemoveAt(GameData.Rng.Next(chars.Count));
                    break;

                case 1:
                    var positions = Enumerable.Range(0, chars.Count)
                        .OrderBy(_ => GameData.Rng.Next())
                        .Take(GameData.Rng.Next(1, 3))
                        .ToList();
                    foreach (int pos in positions)
                        chars[pos] = (char)('A' + GameData.Rng.Next(26));
                    break;

                default:
                    for (int i = GameData.Rng.Next(1, 3); i > 0; i--)
                        chars.Insert(GameData.Rng.Next(chars.Count + 1), (char)('0' + GameData.Rng.Next(10)));
                    break;
            }

            string badId = new string(chars.ToArray());

            var card = new StudentIdCard(badId, record.Major, GameData.ValidExpiryYear());
            return new InvalidIdFormatAnomaly(name, age, card);
        }

        private static Anomaly CreateAgeMismatch(string name, int age, StudentRecord record)
        {
            // The card shows a different age from the registry's. Everything else on the card is correct.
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
