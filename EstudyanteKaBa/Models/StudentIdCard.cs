using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Models
{
    // The physical card the visitor hands over.
    // Read-only after creation: nobody can edit a printed card.
    public class StudentIdCard(string idNumber, string major, int expiryYear)
    {
        public string IdNumber { get; } = idNumber;
        public string Major { get; } = major;
        public int ExpiryYear { get; } = expiryYear;
    }
}
