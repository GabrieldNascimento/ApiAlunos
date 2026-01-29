using ApiAlunos.Exceptions.InvalidData;
using ApiAlunos.Models.Enums;
using System.Text.RegularExpressions;

namespace ApiAlunos.Models.Entities
{
    public class Student
    {
        // Properties
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }
        public DateTime DateOfBirth { get; private set; }
        public Course StudentCourse { get; private set; }

        public int Age => CalculateAge(DateOfBirth, DateTime.Today);

        // Consts
        private const int MaxAge = 130;
        private const int MinAge = 17;

        // Constructor
        public Student(string name, string email, DateTime dateOfBirth, Course course) {
            Id = Guid.NewGuid();
            SetName(name);
            SetEmail(email);
            SetDateOfBirth(dateOfBirth);
            SetCourse(course);
        }

        // Set Methods

        public void SetName(string name) {
            if (string.IsNullOrWhiteSpace(name)) {
                throw new InvalidStudentNameException("Student name cannot be empty or whitespace.");
            }

            Name = name;
        }

        public void SetEmail(string email) {
            if (string.IsNullOrWhiteSpace(email)) {
                throw new InvalidStudentEmailException("Student email cannot be empty.");
            }

            if (email.Length < 5 || email.Length > 254) {
                throw new InvalidStudentEmailException("Student email length must be between 5 and 254 characters.");
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) {
                throw new InvalidStudentEmailException("Student email format is invalid.");
            }

            Email = email;
        }

        public void SetDateOfBirth(DateTime dateOfBirth) {
            var today = DateTime.Today;

            if (dateOfBirth > today) {
                throw new InvalidStudentDateOfBirthException("Date of birth cannot be in the future.");
            }

            var age = CalculateAge(dateOfBirth, today);

            if (age < MinAge || age > MaxAge) {
                throw new InvalidStudentDateOfBirthException($"Age must be between {MinAge} and {MaxAge}.");
            }

            DateOfBirth = dateOfBirth;
        }

        private void SetCourse(Course course) {
            if (!Enum.IsDefined(typeof(Course), course)) {
                throw new InvalidStudentCourseException("The selected course is invalid.");
            }

            StudentCourse = course;
        }

        // Change Methods
        public void ChangeCourse(Course course) {
            if (course == StudentCourse) {
                return;
            }

            SetCourse(course);
        }

        // Helper
        private static int CalculateAge(DateTime birthDate, DateTime today) {
            var age = today.Year - birthDate.Year;

            if (birthDate.Date > today.AddYears(-age)) {
                age--;
            }

            return age;
        }

    }
}
