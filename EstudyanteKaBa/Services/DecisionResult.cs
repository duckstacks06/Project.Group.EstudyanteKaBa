using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Services
{
    // What GameManager hands back after the player decides
    public readonly record struct DecisionResult(bool Correct, string Explanation);
}
