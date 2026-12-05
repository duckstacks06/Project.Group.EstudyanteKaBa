using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Models
{
    public class IdMismatchAnomaly(string name, int age, StudentIdCard fakeCard)
        : Anomaly(name, age, fakeCard)
    {
        public override string FlawType =>
            "the ID number does not match the registry or is malformed (wrong length or contains letters)";
    }
}