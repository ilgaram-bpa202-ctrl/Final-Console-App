using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Console_App
{
    internal class StudentNotFoundException : Exception
    {
        public StudentNotFoundException(string message = "Telebe tapılmadı!") : base(message) { }
    }
}
