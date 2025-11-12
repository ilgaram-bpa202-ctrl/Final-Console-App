//using SchoolApp.Models;
//using SchoolApp.Helpers;
//using SchoolApp.Exceptions;
//using SchoolApp.Data;
using System.Text.Json;
using Final_Console_App;

namespace SchoolApp
{
    internal class Program
    {
        static void Main()
        {
            Database.LoadData();
            int choice;

            do
            {
                Console.WriteLine("MENU:");
                Console.WriteLine("1. Classroom yarat");
                Console.WriteLine("2. Student yarat");
                Console.WriteLine("3. Butun telebeleri goster");
                Console.WriteLine("4. Secilmis sinifdeki telebeleri goster");
                Console.WriteLine("5. Telebe sil");
                Console.WriteLine("0. Cıxıs");
                Console.Write("Seciminizi daxil edin: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Yanlış seçim!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        CreateClassroom();
                        break;
                    case 2:
                        CreateStudent();
                        break;
                    case 3:
                        ShowAllStudents();
                        break;
                    case 4:
                        ShowStudentsInClass();
                        break;
                    case 5:
                        DeleteStudent();
                        break;
                    case 0:
                        Database.SaveData();
                        Console.WriteLine("Proqram dayandırıldı.");
                        break;
                    default:
                        Console.WriteLine("Yanlış seçim!");
                        break;
                }

            } while (choice != 0);
        }

        static void CreateClassroom()
        {
            Console.Write("Sinifin adını daxil edin: ");
            string name = Console.ReadLine();
            while (!name.IsNormal())
            {
                Console.WriteLine("Yanlış format!:");
                Console.Write("Sinifin adını yenidən daxil edin: ");
                name = Console.ReadLine();
            }

            Console.Write("Sinif tipi (1 - Backend, 2 - Frontend): ");
            string typeInput = Console.ReadLine();

            ClassroomType type = typeInput == "1" ? ClassroomType.Backend :
                                 typeInput == "2" ? ClassroomType.Frontend :
                                 throw new Exception("Yanlış tip seçimi.");

            Classroom classroom = new Classroom(name, type);
            Database.Classrooms.Add(classroom);
            Database.SaveData();
            Console.WriteLine("Sinif yaradıldı.");
        }

        static void CreateStudent()
        {
            if (Database.Classrooms.Count == 0)
                throw new ClassroomNotFoundException("Sistemdə heç bir sinif yoxdur!");

            Console.Write("Tələbənin adı: ");
            string name = Console.ReadLine();
            while (!name.IsNormal())
            {
                Console.WriteLine("Ad düzgün formatda deyil! (Böyük hərflə başlasın, minimum 3 simvol)");
                Console.Write("Tələbənin adını yenidən daxil edin: ");
                name = Console.ReadLine();
            }

            Console.Write("Tələbənin soyadı: ");
            string surname = Console.ReadLine();
            while (!surname.IsNormal())
            {
                Console.WriteLine("Soyad düzgün formatda deyil!");
                Console.Write("Soyadı yenidən daxil edin: ");
                surname = Console.ReadLine();
            }

            Console.WriteLine("Siniflər:");
            for (int i = 0; i < Database.Classrooms.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Database.Classrooms[i].Name} ({Database.Classrooms[i].Type})");
            }

            Console.Write("Tələbənin sinif nömrəsini daxil edin: ");
            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > Database.Classrooms.Count)
            {
                Console.WriteLine("Yanlış sinif seçimi!");
                return;
            }

            Student student = new Student(name, surname);
            var classroom = Database.Classrooms[index - 1];
            classroom.AddStudent(student);

            Database.SaveData();
            Console.WriteLine("Tələbə əlavə olundu.");
        }

        static void ShowAllStudents()
        {
            var all = Database.Classrooms.SelectMany(c => c.Students).ToList();

            if (all.Count == 0)
            {
                Console.WriteLine("Heç bir tələbə yoxdur.");
                return;
            }

            foreach (var s in all)
                Console.WriteLine($"ID: {s.Id} | {s.Name} {s.Surname}");
        }

        static void ShowStudentsInClass()
        {
            Console.WriteLine("Siniflər:");
            for (int i = 0; i < Database.Classrooms.Count; i++)
                Console.WriteLine($"{i + 1}. {Database.Classrooms[i].Name}");

            Console.Write("Sinif nömrəsini daxil edin: ");
            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > Database.Classrooms.Count)
            {
                Console.WriteLine("Yanlış seçim!");
                return;
            }

            var classroom = Database.Classrooms[index - 1];
            if (classroom.Students.Count == 0)
            {
                Console.WriteLine("Bu sinifdə tələbə yoxdur.");
                return;
            }

            foreach (var s in classroom.Students)
                Console.WriteLine($"ID: {s.Id} | {s.Name} {s.Surname}");
        }

        static void DeleteStudent()
        {
            Console.Write("Silinməli tələbənin ID-sini daxil edin: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Yanlış ID formatı!");
                return;
            }

            foreach (var classroom in Database.Classrooms)
            {
                try
                {
                    classroom.Delete(id);
                    Database.SaveData();
                    Console.WriteLine("Tələbə silindi.");
                    return;
                }
                catch (StudentNotFoundException)
                {
                    continue;
                }
            }

            throw new StudentNotFoundException("Bu ID-yə uyğun tələbə tapılmadı.");
        }
    }
}
