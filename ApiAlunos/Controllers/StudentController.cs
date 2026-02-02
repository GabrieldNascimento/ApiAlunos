using ApiAlunos.Application.DTOs;
using ApiAlunos.Application.Pagination;
using ApiAlunos.Application.Services;
using ApiAlunos.Exceptions.InvalidData;
using ApiAlunos.Exceptions.InvalidUse;
using ApiAlunos.Models.Entities;
using ApiAlunos.Models.Enums;
using Microsoft.AspNetCore.Mvc;

namespace ApiAlunos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ILogger _logger;
        public StudentsController(IStudentService studentService, ILogger loger) {
            _studentService = studentService;
            _logger = loger;
        }

        // GET: api/students?page=1&pageSize=10
        // GET: api/students?course=Math&age=20&name=John
        [HttpGet]
        public async Task<ActionResult<PagedResult<StudentResponse>>> GetAll(
            [FromQuery] PageRequest pagination,
            [FromQuery] Course? course = null,
            [FromQuery] int? age = null,
            [FromQuery] string? name = null) {
            PagedResult<StudentResponse> students;

            if (course.HasValue)
                students = await _studentService.GetByCourseAsync(course.Value, pagination);
            else if (age.HasValue)
                students = await _studentService.GetByAgeAsync(age.Value, pagination);
            else if (!string.IsNullOrWhiteSpace(name)) {
                var student = await _studentService.GetByNameAsync(name);
                if (student == null) throw new StudentNotFoundException();

                return Ok(PagedResult<StudentResponse>.Create(
                    new List<StudentResponse> { student }, 1, 1, 1));
            }
            else
                students = await _studentService.GetAllAsync(pagination);

            if (students.Items.Count == 0)
                throw new StudentNotFoundException();

            return Ok(students);
        }

        // GET: api/students/{id}
        [HttpGet("{id:Guid}", Name = "GetStudentById")]
        public async Task<ActionResult<StudentResponse>> GetById(Guid id) {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null) throw new StudentNotFoundException();
            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public async Task<ActionResult<StudentResponse>> Create([FromBody] CreateStudentRequest request,[FromQuery] Course course) {
            if (request == null || !ModelState.IsValid)
                    return BadRequest("Invalid student data.");

            var newStudent = await _studentService.CreateStudentAsync(request, course);
            _logger.LogInformation("Student {StudentId} created successfully", newStudent.Id);
            return CreatedAtRoute(
                "GetStudentById",
                new { id = newStudent.Id },
                newStudent
            );
        }

        // PATCH: api/students/{id}
        [HttpPatch("{id:Guid}")]
        public async Task<ActionResult<StudentResponse>> Patch(
            Guid id,
            [FromBody] PatchStudentRequest request) {
            if (request == null || !ModelState.IsValid) {
                _logger.LogWarning("Invalid patch data for Student {StudentId}", id);
                return BadRequest("Invalid patch data.");
            }


            var updatedStudent = await _studentService.PatchStudentAsync(id, request);
            return Ok(updatedStudent);
        }

        // PUT: api/students/{id}/course
        [HttpPut("{id:Guid}/course")]
        public async Task<ActionResult<StudentResponse>> ChangeCourse(Guid id, [FromBody] Course newCourse) {
            var updatedStudent = await _studentService.ChangeStudentCourseAsync(id, newCourse);
            _logger.LogInformation("Student {StudentId} successfully changed course", id);

            return Ok(updatedStudent);
        }

        [HttpDelete("{id:Guid}")]
        public async Task<ActionResult<bool>> Delete(Guid id) {
            var removed = await _studentService.RemoveEntityAsync(id);

            if (removed) {
                _logger.LogInformation("Student {StudentId} successfully removed!", id);
                return Ok(true); // operação bem-sucedida
            }
            else {
                _logger.LogWarning("Attempted to remove Student {StudentId} but nothing was affected!", id);
                return NotFound(false); // não havia entidade para remover
            }
        }

    }
}
