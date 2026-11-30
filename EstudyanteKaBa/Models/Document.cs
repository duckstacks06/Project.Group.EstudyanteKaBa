using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Models
{
    public class StudentIdCard(string idNumber, string major)
    {
        public string IdNumber { get; set; } = idNumber;
        public string Major { get; set; } = major;
    }
}
