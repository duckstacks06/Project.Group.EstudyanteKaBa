using EstudyanteKaBa.Factories;
using EstudyanteKaBa.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Services
{
    // Owns ALL game rules and state. Forms only ask it questions and display answers.
    public static class GameManager
    {
        public const int MaxMistakes = 3;

        // ENCAPSULATION: anyone can READ these, only GameManager can CHANGE them
        public static Person CurrentVisitor { get; private set; } = null!;
        public static StudentRecord CurrentRecord { get; private set; } = null!;
        public static int Score { get; private set; }
        public static int Mistakes { get; private set; }

        public static bool IsGameOver => Mistakes >= MaxMistakes;

        // Call at the start of every new game
        public static void Reset()
        {
            Score = 0;
            Mistakes = 0;
        }

        public static void ProgressToNextVisitor()
        {
            var (visitor, record) = VisitorFactory.CreateRandomVisitor();
            CurrentVisitor = visitor;
            CurrentRecord = record;

            // Developer safety net (only runs in Debug builds):
            // the "answer key" and the visible card data must agree.
            Debug.Assert(
                visitor.VerifyDocuments() == DocumentsMatchRecord(visitor, record),
                "A visitor's card flaw is not visible to the player!");
        }

        public static DecisionResult Decide(bool approved)
        {
            bool visitorIsValid = CurrentVisitor.VerifyDocuments();
            bool correct = approved == visitorIsValid;

            if (correct) Score++;
            else Mistakes++;

            return new DecisionResult(correct, CurrentVisitor.DescribeVerdict());
        }

        private static bool DocumentsMatchRecord(Person person, StudentRecord record)
        {
            StudentIdCard card = person.PhysicalCard;
            return card.IdNumber == record.IdNumber
                && card.Major == record.Major
                && card.ExpiryYear >= DateTime.Now.Year
                && person.Age == record.Age;
        }
    }
}
