using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_Console_App
{
    public class Classroom
    {
        private static int _idCounter = 1;

        public int Id { get; set; }
        public string Name { get; set; }
        public ClassroomType Type { get; set; }
        public List<Student> Students { get; set; }

        public Classroom(string name, ClassroomType type)
        {
            Id = _idCounter++;
            Name = name;
            Type = type;
            Students = new List<Student>();
        }

        public void AddStudent(Student student)
        {
            int limit = Type == ClassroomType.Backend ? 20 : 15;
            if (Students.Count >= limit)
            {
                Console.WriteLine("Sinif limiti dolub!");
                return;
            }
            Students.Add(student);
        }

        public Student FindId(int id)
        {
            var student = Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
                throw new StudentNotFoundException("Telebe tapılmadı!");
            return student;
        }

        public void Delete(int id)
        {
            var student = Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
                throw new StudentNotFoundException();
            Students.Remove(student);
        }
    }
}
