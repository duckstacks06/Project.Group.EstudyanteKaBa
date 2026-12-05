using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Models
{
    // A fake whose card ID is a malformed version of the real one
    // (digits missing, digits replaced by letters, or extra digits).
    public class InvalidIdFormatAnomaly(string name, int age, StudentIdCard fakeCard)
        : Anomaly(name, age, fakeCard)
    {
        public override string FlawType => "the ID number is malformed (wrong length or contains letters)";
    }
}
