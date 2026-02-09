using ApiAlunos.Application.DTOs.Students;
using ApiAlunos.Application.Pagination;
using ApiAlunos.Application.Services;
using ApiAlunos.Exceptions.InvalidData;
using ApiAlunos.Exceptions.InvalidUse;
using ApiAlunos.Models.Entities;
using ApiAlunos.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ApiAlunos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentsController> _logger;
        public StudentsController(IStudentService studentService, ILogger<StudentsController> loger) {
            _studentService = studentService;
            _logger = loger;
        }

        // GET: api/students?page=1&pageSize=10
        // GET: api/students?course=Math&age=20&name=John
        [Authorize(Policy = "StudentsRead")]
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
        [Authorize(Policy = "StudentsRead")]
        [HttpGet("{id:Guid}", Name = "GetStudentById")]
        public async Task<ActionResult<StudentResponse>> GetById(Guid id) {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null) throw new StudentNotFoundException();
            return Ok(student);
        }

        // POST: api/students
        [Authorize(Policy = "StudentsCreate")]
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
        [Authorize(Policy = "StudentsUpdate")]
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
        [Authorize(Policy = "StudentsUpdate")]
        [HttpPut("{id:Guid}/course")]
        public async Task<ActionResult<StudentResponse>> ChangeCourse(Guid id, [FromBody] Course newCourse) {
            var updatedStudent = await _studentService.ChangeStudentCourseAsync(id, newCourse);
            _logger.LogInformation("Student {StudentId} successfully changed course", id);

            return Ok(updatedStudent);
        }

        [Authorize(Policy = "StudentsDelete")]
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
