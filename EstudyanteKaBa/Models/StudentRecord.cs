using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Models
{
    // What the desk computer says is TRUE about this student.
    // Replaces the old SystemDatabase dictionary.
    public record StudentRecord(string Name, string IdNumber, string Major, int Age);
}
