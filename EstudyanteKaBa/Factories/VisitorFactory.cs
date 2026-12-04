using EstudyanteKaBa.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Factories
{
    // Decides WHO shows up. GameManager no longer knows how people are made.
    public static class VisitorFactory
    {
        public static (Person Visitor, StudentRecord Record) CreateRandomVisitor(int anomalyChancePercent = 30)
        {
            string name = GameData.Pick(GameData.Names);
            int age = GameData.Rng.Next(18, 25);
            string major = GameData.Pick(GameData.Majors);

            var record = new StudentRecord(name, GameData.NewIdNumber(), major, age);

            Person visitor;
            if (GameData.Rng.Next(100) < anomalyChancePercent)
                visitor = AnomalyFactory.CreateRandomAnomaly(name, age, record);
            else
                visitor = StudentFactory.CreateStudent(name, age, record);

            return (visitor, record);
        }
    }
}
