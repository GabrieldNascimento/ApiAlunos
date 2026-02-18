using ApiAlunos.Application.DTOs.Students;
using ApiAlunos.Application.Pagination;
using ApiAlunos.Application.Services.Students.Interfaces;
using ApiAlunos.Exceptions.InvalidData;
using ApiAlunos.Exceptions.InvalidUse;
using ApiAlunos.Infrastructure.Repositories;
using ApiAlunos.Infrastructure.UnitOfWork;
using ApiAlunos.Models.Entities;
using ApiAlunos.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ApiAlunos.Application.Services.Students
{
    public class StudentsService : IStudentService
    {
        private readonly IStudentRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<StudentsService> _logger;


        public StudentsService(IStudentRepository repository, IUnitOfWork unitOfWork, ILogger<StudentsService> logger)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        // -----------------------------
        // Queries with pagination
        // -----------------------------
        public async Task<PagedResult<StudentResponse>> GetAllAsync(PageRequest pagination)
        {
            var pagedStudents = await _repository.GetAllAsync(pagination);
            _logger.LogInformation("Retrieved {Count} students for page {Page}", pagedStudents.Items.Count, pagination.Page);
            return MapToResponse(pagedStudents);
        }

        public async Task<PagedResult<StudentResponse>> GetByCourseAsync(Course course, PageRequest pagination)
        {
            ValidateCourse(course);
            var pagedStudents = await _repository.GetByCourseAsync(course, pagination);
            _logger.LogInformation("Retrieved {Count} students for course {Course} on page {Page}", pagedStudents.Items.Count, course, pagination.Page);
            return MapToResponse(pagedStudents);
        }

        public async Task<PagedResult<StudentResponse>> GetByAgeAsync(int age, PageRequest pagination)
        {
            if (age < 0 || age > 130)
            {
                _logger.LogWarning("Invalid age parameter: {Age}", age);
                throw new InvalidStudentDateOfBirthException("Age must be between 0 and 130.");
            }

            var pagedStudents = await _repository.GetByAgeAsync(age, pagination);
            _logger.LogInformation("Retrieved {Count} students with age {Age} on page {Page}", pagedStudents.Items.Count, age, pagination.Page);
            return MapToResponse(pagedStudents);
        }

        // -----------------------------
        // Query by unique identifier
        // -----------------------------
        public async Task<StudentResponse?> GetByNameAsync(string name)
        {
            var student = await _repository.GetByNameAsync(name);
            if (student == null)
            {
                _logger.LogWarning("Student with name {Name} not found", name);
                return null;
            }

            _logger.LogInformation("Retrieved student {StudentId} by name {Name}", student.Id, name);
            return MapToResponse(student);
        }

        public async Task<StudentResponse?> GetByIdAsync(Guid id)
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null)
            {
                _logger.LogWarning("Student with ID {StudentId} not found", id);
                return null;
            }

            _logger.LogInformation("Retrieved student {StudentId}", student.Id);
            return MapToResponse(student);
        }

        // -----------------------------
        // Business operations
        // -----------------------------
        public async Task<StudentResponse> CreateStudentAsync(CreateStudentRequest request, Course course)
        {
            ValidateCourse(course);

            if (await _repository.NameExistsAsync(request.Name))
            {
                _logger.LogWarning("Attempt to create student with existing name {Name}", request.Name);
                throw new InvalidStudentNameException("Student name already exists.");
            }

            var student = new Student(request.Name, request.Email, request.DateOfBirth, course);

            _repository.Add(student);
            await _unitOfWork.CommitAsync();

            _logger.LogInformation("Student {StudentId} created internally", student.Id);
            return MapToResponse(student);
        }

        public async Task<StudentResponse> PatchStudentAsync(Guid id, PatchStudentRequest request)
        {
            var student = await _repository.GetByIdAsync(id)
                          ?? throw new StudentNotFoundException(id);

            bool hasChange = false;
            if (request.Name is not null) hasChange |= student.SetName(request.Name);
            if (request.Email is not null) hasChange |= student.SetEmail(request.Email);
            if (request.DateOfBirth.HasValue) hasChange |= student.SetDateOfBirth(request.DateOfBirth.Value);

            if (hasChange)
            {
                await _unitOfWork.CommitAsync();
                _logger.LogInformation("Student {StudentId} patched successfully", student.Id);
            }
            else
            {
                _logger.LogInformation("Patch called for Student {StudentId} but no changes detected", student.Id);
            }

            return MapToResponse(student);
        }

        public async Task<bool> RemoveEntityAsync(Guid id)
        {
            await _repository.RemoveAsync(id);
            var removed = await _unitOfWork.CommitAsync();

            if (removed)
                _logger.LogInformation("Entidade {EntityId} removida com sucesso.", id);
            else
                _logger.LogWarning("Nenhuma linha afetada ao tentar remover a entidade {EntityId}.", id);

            return removed;
        }


        public async Task<StudentResponse> ChangeStudentCourseAsync(Guid id, Course newCourse)
        {
            ValidateCourse(newCourse);

            var student = await _repository.GetByIdAsync(id)
                          ?? throw new StudentNotFoundException(id);

            bool hasChange = student.ChangeCourse(newCourse);

            if (hasChange)
            {
                await _unitOfWork.CommitAsync();
                _logger.LogInformation("Student {StudentId} course changed to {Course}", student.Id, newCourse);
            }
            else
            {
                _logger.LogInformation("ChangeCourse called for Student {StudentId} but course was already {Course}", student.Id, newCourse);
            }

            return MapToResponse(student);
        }

        // -----------------------------
        // Mapping helpers / Helpers
        // -----------------------------
        private StudentResponse MapToResponse(Student student)
        {
            return new StudentResponse(
                student.Id,
                student.Name,
                student.Age,
                student.Email
            );
        }

        private PagedResult<StudentResponse> MapToResponse(PagedResult<Student> pagedStudents)
        {
            var mappedItems = pagedStudents.Items.Select(MapToResponse).ToList();
            return PagedResult<StudentResponse>.Create(
                mappedItems,
                pagedStudents.Page,
                pagedStudents.PageSize,
                pagedStudents.TotalItems
            );
        }

        public static void ValidateCourse(Course course)
        {
            if (!Enum.IsDefined(typeof(Course), course))
            {
                throw new InvalidStudentCourseException("The specified course is invalid.");
            }
        }
    }
}
