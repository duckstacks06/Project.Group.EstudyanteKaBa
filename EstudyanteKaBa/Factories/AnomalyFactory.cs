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
    }
}
