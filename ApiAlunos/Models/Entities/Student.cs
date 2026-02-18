using ApiAlunos.Exceptions.InvalidData;
using ApiAlunos.Models.Enums;
using System.Text.RegularExpressions;

namespace ApiAlunos.Models.Entities
{

    /// <summary>
    /// Represents a student within the system.
    /// Encapsulates business rules related to identity,
    /// age validation, email validation and course assignment.
    /// </summary>
    public class Student : Entity
    {
        // Properties
        public string Name { get; private set; }
        public string Email { get; private set; }
        public DateTime DateOfBirth { get; private set; }
        public Course StudentCourse { get; private set; }

        public int Age => CalculateAge(DateOfBirth, DateTime.Today);

        // Consts
        private const int MaxAge = 130;
        private const int MinAge = 17;

        // Constructor
        public Student(string name, string email, DateTime dateOfBirth, Course studentCourse) {
            Id = Guid.NewGuid();
            SetName(name);
            SetEmail(email);
            SetDateOfBirth(dateOfBirth);
            SetCourse(studentCourse);
        }

        // Set Methods

        public bool SetName(string name) {
            if (string.IsNullOrWhiteSpace(name)) {
                throw new InvalidStudentNameException("Student name cannot be empty or whitespace.");
            }
            if (String.Equals(name, Name, StringComparison.Ordinal)) return false;
            
            Name = name;
            return true;
        }

        public bool SetEmail(string email) {
            if (string.IsNullOrWhiteSpace(email)) {
                throw new InvalidStudentEmailException("Student email cannot be empty.");
            }

            if (email.Length < 5 || email.Length > 254) {
                throw new InvalidStudentEmailException("Student email length must be between 5 and 254 characters.");
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) {
                throw new InvalidStudentEmailException("Student email format is invalid.");
            }

            if (String.Equals(email, Email, StringComparison.Ordinal)) return false;

            Email = email;
            return true;
        }

        public bool SetDateOfBirth(DateTime dateOfBirth) {
            var today = DateTime.Today;

            if (dateOfBirth > today) {
                throw new InvalidStudentDateOfBirthException("Date of birth cannot be in the future.");
            }

            var age = CalculateAge(dateOfBirth, today);

            if (age < MinAge || age > MaxAge) {
                throw new InvalidStudentDateOfBirthException($"Age must be between {MinAge} and {MaxAge}.");
            }

            if (DateOfBirth == dateOfBirth) return false;

            DateOfBirth = dateOfBirth;
            return true;
        }

        private bool SetCourse(Course studentCourse) {
            if (!Enum.IsDefined(typeof(Course), studentCourse)) {
                throw new InvalidStudentCourseException("The selected course is invalid.");
            }

            if (StudentCourse == studentCourse) return false;

            StudentCourse = studentCourse;
            return true;
        }

        // Change Methods
            //Semantic boundary
        public bool ChangeCourse(Course course) {
            return SetCourse(course);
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
