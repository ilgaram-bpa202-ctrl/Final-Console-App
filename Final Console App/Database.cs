using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Final_Console_App
{
    public static class Database
    {
        private static string _path = "database.json";
        public static List<Classroom> Classrooms { get; set; } = new List<Classroom>();

        public static void SaveData()
        {
            var json = JsonSerializer.Serialize(Classrooms, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_path, json);
        }

        public static void LoadData()
        {
            if (!File.Exists(_path)) return;
            var json = File.ReadAllText(_path);
            if (!string.IsNullOrWhiteSpace(json))
                Classrooms = JsonSerializer.Deserialize<List<Classroom>>(json);
        }
    }
}
