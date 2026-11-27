using System;
using System.Collections.Generic;
using BLL;
using DAL;
using Xunit;

namespace BLL.Tests
{
    public class StubStudentRepository : IStudentRepository
    {
        public List<Student> Data { get; set; } = new List<Student>();
        public List<Student> GetAll() => new List<Student>(Data);
        public void SaveAll(List<Student> students) => Data = new List<Student>(students);
    }

    public class StudentServiceTests
    {
        [Fact]
        public void CountStudentsWithIdealWeight_ReturnsCorrectCount()
        {
            // Arrange
            var stub = new StubStudentRepository
            {
                Data = new List<Student>
                {
                    new Student { FirstName = "Іван", LastName = "Петренко", Height = 180, Weight = 70, StudentId = "KB01" },
                    new Student { FirstName = "Олена", LastName = "Коваль", Height = 165, Weight = 55, StudentId = "KB02" },
                    new Student { FirstName = "Тарас", LastName = "Сидоренко", Height = 175, Weight = 80, StudentId = "KB03" }
                }
            };
            var service = new StudentService(stub);

            // Act
            int result = service.CountStudentsWithIdealWeight();

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public void AddStudent_ValidStudent_SavesToRepository()
        {
            // Arrange
            var stub = new StubStudentRepository();
            var service = new StudentService(stub);
            var student = new Student { FirstName = "Микола", LastName = "Качула", Height = 182, Weight = 72, StudentId = "KB07" };

            // Act
            service.AddStudent(student);

            // Assert
            Assert.Single(stub.Data);
            Assert.Equal("KB07", stub.Data[0].StudentId);
        }

        [Fact]
        public void AddStudent_InvalidData_ThrowsArgumentException()
        {
            // Arrange
            var stub = new StubStudentRepository();
            var service = new StudentService(stub);
            var badStudent = new Student { FirstName = "", LastName = "Тест", Height = 100, Weight = -5 };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => service.AddStudent(badStudent));
            Assert.Throws<ArgumentNullException>(() => service.AddStudent(null!));
            Assert.Throws<ArgumentNullException>(() => new StudentService(null!));
        }

        [Fact]
        public void MakeStudentRideBicycle_ExistingStudent_ReturnsExpectedMessage()
        {
            // Arrange
            var stub = new StubStudentRepository
            {
                Data = new List<Student>
                {
                    new Student { FirstName = "Андрій", LastName = "Мельник", Height = 178, Weight = 68, StudentId = "KB10" }
                }
            };
            var service = new StudentService(stub);

            // Act
            string message = service.MakeStudentRideBicycle("KB10");

            // Assert
            Assert.Equal("Андрій Мельник катається на велосипеді.", message);
        }

        [Fact]
        public void MakeStudentRideBicycle_UnknownStudent_ThrowsInvalidOperationException()
        {
            // Arrange
            var stub = new StubStudentRepository();
            var service = new StudentService(stub);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => service.MakeStudentRideBicycle("NONE"));
        }
    }
}