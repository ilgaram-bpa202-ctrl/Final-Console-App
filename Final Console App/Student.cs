using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Console_App
{
    public class Student
    {
        private static int _idCounter = 1;
        public int Id { get;private set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public Student(string name,string surname)
        {
            Id = _idCounter++;
            Name = name;
            Surname = surname;
        }
    }
}
