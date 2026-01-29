using ApiAlunos.Application.DTOs;
using ApiAlunos.Application.Pagination;
using ApiAlunos.Exceptions.InvalidData;
using ApiAlunos.Infrastructure.Repositories;
using ApiAlunos.Infrastructure.UnitOfWork;
using ApiAlunos.Models.Entities;
using ApiAlunos.Models.Enums;

namespace ApiAlunos.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public StudentService(IStudentRepository repository, IUnitOfWork unitOfWork) {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        // -----------------------------
        // Checks
        // -----------------------------
        public async Task<bool> ExistsAsync(Guid id) =>
            await _repository.ExistsAsync(id);

        public async Task<bool> NameExistsAsync(string name) =>
            await _repository.NameExistsAsync(name);

        // -----------------------------
        // Queries with pagination
        // -----------------------------
        public async Task<PagedResult<StudentResponse>> GetAllAsync(PageRequest pagination) {
            var pagedStudents = await _repository.GetAllAsync(pagination);
            return MapToResponse(pagedStudents);
        }

        public async Task<PagedResult<StudentResponse>> GetByCourseAsync(Course course, PageRequest pagination) {
            if (!Enum.IsDefined(typeof(Course), course))
                throw new InvalidStudentCourseException("The specified course is invalid.");

            var pagedStudents = await _repository.GetByCourseAsync(course, pagination);
            return MapToResponse(pagedStudents);
        }

        public async Task<PagedResult<StudentResponse>> GetByAgeAsync(int age, PageRequest pagination) {
            if (age < 0 || age > 130)
                throw new InvalidStudentDateOfBirthException("Age must be between 0 and 130.");

            var pagedStudents = await _repository.GetByAgeAsync(age, pagination);
            return MapToResponse(pagedStudents);
        }

        // -----------------------------
        // Query by unique identifier
        // -----------------------------
        public async Task<StudentResponse?> GetByNameAsync(string name) {
            var student = await _repository.GetByNameAsync(name);
            return student == null ? null : MapToResponse(student);
        }

        // -----------------------------
        // Business operations
        // -----------------------------
        public async Task<StudentResponse> CreateStudentAsync(CreateStudentRequest request, Course course) {
            if (!Enum.IsDefined(typeof(Course), course))
                throw new InvalidStudentCourseException("The specified course is invalid.");

            if (await _repository.NameExistsAsync(request.Name))
                throw new InvalidStudentNameException("Student name already exists.");

            var student = new Student(request.Name, request.Email, request.DateOfBirth, course);

            _repository.Add(student);
            await _unitOfWork.CommitAsync(); // <--- Commit via UnitOfWork

            return MapToResponse(student);
        }

        public async Task<StudentResponse> UpdateStudentAsync(Guid id, UpdateStudentRequest request) {
            var student = await _repository.GetByIdAsync(id)
                          ?? throw new Exception("Student not found.");

            student.SetName(request.Name);
            student.SetEmail(request.Email);
            student.SetDateOfBirth(request.DateOfBirth);

            await _repository.UpdateAsync(id, student);
            await _unitOfWork.CommitAsync(); // <--- Commit via UnitOfWork

            return MapToResponse(student);
        }

        public async Task<StudentResponse> ChangeStudentCourseAsync(Guid id, Course newCourse) {
            if (!Enum.IsDefined(typeof(Course), newCourse))
                throw new InvalidStudentCourseException("The specified course is invalid.");

            var student = await _repository.GetByIdAsync(id)
                          ?? throw new Exception("Student not found.");

            student.ChangeCourse(newCourse);

            await _repository.UpdateAsync(id, student);
            await _unitOfWork.CommitAsync(); // <--- Commit via UnitOfWork

            return MapToResponse(student);
        }

        // -----------------------------
        // Mapping helpers
        // -----------------------------
        private StudentResponse MapToResponse(Student student) {
            return new StudentResponse(
                student.Id,
                student.Name,
                student.Age,
                student.Email
            );
        }

        private PagedResult<StudentResponse> MapToResponse(PagedResult<Student> pagedStudents) {
            var mappedItems = pagedStudents.Items.Select(MapToResponse).ToList();
            return PagedResult<StudentResponse>.Create(
                mappedItems,
                pagedStudents.Page,
                pagedStudents.PageSize,
                pagedStudents.TotalItems
            );
        }
    }



}
