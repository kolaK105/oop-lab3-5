using System;
using System.Collections.Generic;
using DAL;

namespace BLL
{
    public class StudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public void AddStudent(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));
            if (string.IsNullOrWhiteSpace(student.LastName) || string.IsNullOrWhiteSpace(student.FirstName))
                throw new ArgumentException("Прізвище та ім'я обов'язкові.");
            if (student.Height <= 110 || student.Weight <= 0)
                throw new ArgumentException("Некоректний ріст або вага.");

            List<Student> students = _repository.GetAll();
            students.Add(student);
            _repository.SaveAll(students);
        }

        public int CountStudentsWithIdealWeight()
        {
            List<Student> students = _repository.GetAll();
            int count = 0;
            foreach (Student s in students)
            {
                if (s.HasIdealWeight())
                    count++;
            }
            return count;
        }

        public string MakeStudentRideBicycle(string studentId)
        {
            List<Student> students = _repository.GetAll();
            Student? found = students.Find(s => s.StudentId == studentId);
            if (found == null)
                throw new InvalidOperationException("Студента не знайдено.");

            return found.RideBicycle();
        }
    }
}