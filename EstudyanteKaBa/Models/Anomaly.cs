using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Models
{
    /// An entity mimicking a human but containing falsified info.
    public class Anomaly(string name, int age, string flawType, StudentIdCard fakeCard)
        : Person(name, age)
    {
        public string FlawType { get; set; } = flawType;

        // Composition: The Anomaly also "Has-A" physical ID card, but its parameters are flawed.
        public StudentIdCard PhysicalCard { get; set; } = fakeCard;

        /// Polymorphism: Anomalies are security threats and always fail validation.
        public override bool VerifyDocuments()
        {
            return false;
        }
    }
}
