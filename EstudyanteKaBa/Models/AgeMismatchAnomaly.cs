using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Models
{
    // A fake whose card shows an age different from the age in the registry.
    public class AgeMismatchAnomaly(string name, int age, StudentIdCard fakeCard)
        : Anomaly(name, age, fakeCard)
    {
        public override string FlawType => "the age on the card does not match the registry";
    }
}
