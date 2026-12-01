using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Models
{
    public class WrongMajorAnomaly(string name, int age, StudentIdCard fakeCard)
        : Anomaly(name, age, fakeCard)
    {
        public override string FlawType => "the course on the card does not match the registry";
    }
}
