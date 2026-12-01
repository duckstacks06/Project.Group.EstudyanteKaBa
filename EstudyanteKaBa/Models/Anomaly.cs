using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Models
{
    // Abstract middle layer: Person -> Anomaly -> specific anomaly.
    // Everything shared by ALL anomalies lives here.
    public abstract class Anomaly(string name, int age, StudentIdCard fakeCard)
        : Person(name, age, fakeCard)
    {
        // Each anomaly type explains its own flaw
        public abstract string FlawType { get; }

        // Anomalies always fail validation
        public override bool VerifyDocuments() => false;

        public sealed override string DescribeVerdict() => $"Anomaly: {FlawType}.";
    }
}
