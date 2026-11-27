using System;
using System.Text;
using BLL;
using DAL;

namespace PL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            IStudentRepository repo = new FileStudentRepository("students_35.json");
            StudentService service = new StudentService(repo);

            service.AddStudent(new Student { FirstName = "Микола", LastName = "Качула", Height = 180, Weight = 70, StudentId = "KB07", Passport = "AA123456" });
            Console.WriteLine($"Студентів з ідеальною вагою: {service.CountStudentsWithIdealWeight()}");
            Console.WriteLine(service.MakeStudentRideBicycle("KB07"));
        }
    }
}