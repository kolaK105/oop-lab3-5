using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace DAL
{
    public interface IStudentRepository
    {
        List<Student> GetAll();
        void SaveAll(List<Student> students);
    }

    public class FileStudentRepository : IStudentRepository
    {
        private readonly string _path;

        public FileStudentRepository(string path = "students_35.json")
        {
            _path = path;
        }

        public List<Student> GetAll()
        {
            if (!File.Exists(_path)) return new List<Student>();
            string json = File.ReadAllText(_path, Encoding.UTF8);
            return JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
        }

        public void SaveAll(List<Student> students)
        {
            string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_path, json, Encoding.UTF8);
        }
    }
}