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
        private static readonly Random _random = new();

        /// <summary>
        /// Instantiates a forged StudentIdCard blueprint containing data that breaks ledger synchronization.
        /// </summary>
        public static Anomaly CreateIdMismatchAnomaly(string name, int age, string accurateId, string major)
        {
            // Generate a fake ID string that is guaranteed to not match the system's accurate registry ID
            string forgedId = _random.Next(100000, 999999).ToString();
            while (forgedId == accurateId)
            { 
                forgedId = _random.Next(100000, 999999).ToString();
            }

            // Print the card using the exact same blueprint structure, but with corrupt values
            StudentIdCard fakeCard = new StudentIdCard(forgedId, major);

            // Hand the forged card over to the Anomaly threat instance
            return new Anomaly(name, age, "ID_Mismatch", fakeCard);
        }
    }
}
