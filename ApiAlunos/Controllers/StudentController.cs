using ApiAlunos.Application.DTOs.Students;
using ApiAlunos.Application.Pagination;
using ApiAlunos.Application.Services;
using ApiAlunos.Exceptions.InvalidData;
using ApiAlunos.Exceptions.InvalidUse;
using ApiAlunos.Models.Entities;
using ApiAlunos.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Asp.Versioning;

namespace ApiAlunos.Controllers
{
    /// <summary>
    /// Provides endpoints for managing students.
    /// </summary>
    /// <remarks>
    /// All endpoints require authentication and are protected by specific authorization policies.
    /// Supports pagination and filtering.
    /// </remarks>
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0", Deprecated = false)]
    [ApiController]
    [EnableRateLimiting("PerUser")]
    [Authorize]
    [Produces("application/json")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentsController> _logger;


        public StudentsController(IStudentService studentService, ILogger<StudentsController> loger) {
            _studentService = studentService;
            _logger = loger;
        }



        /// <summary>
        /// Retrieves students with optional pagination and filtering.
        /// </summary>
        /// <param name="pagination">Pagination parameters (page number and page size).</param>
        /// <param name="course">Optional course filter.</param>
        /// <param name="age">Optional age filter.</param>
        /// <param name="name">Optional name filter.</param>
        /// <returns>A paginated list of students.</returns>
        /// <response code="200">Students retrieved successfully.</response>
        /// <response code="404">No students found.</response>
        /// <response code="401">Unauthorized.</response>
        /// <response code="403">Forbidden.</response>
        
        // GET: api/students?page=1&pageSize=10
        // GET: api/students?course=Math&age=20&name=John
        [Authorize(Policy = "StudentsRead")]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PagedResult<StudentResponse>))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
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



        /// <summary>
        /// Retrieves a student by its unique identifier.
        /// </summary>
        /// <param name="id">Student unique identifier.</param>
        /// <returns>The requested student.</returns>
        /// <response code="200">Student found.</response>
        /// <response code="404">Student not found.</response>
        /// <response code="401">Unauthorized.</response>
        /// <response code="403">Forbidden.</response>

        // GET: api/students/{id}
        [Authorize(Policy = "StudentsRead")]
        [HttpGet("{id:Guid}", Name = "GetStudentById")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StudentResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<ActionResult<StudentResponse>> GetById(Guid id) {
            var student = await _studentService.GetByIdAsync(id);
            if (student == null) throw new StudentNotFoundException();
            return Ok(student);
        }



        /// <summary>
        /// Creates a new student.
        /// </summary>
        /// <param name="request">Student data.</param>
        /// <param name="course">Course associated with the student.</param>
        /// <returns>The newly created student.</returns>
        /// <response code="201">Student created successfully.</response>
        /// <response code="400">Invalid request data.</response>
        /// <response code="401">Unauthorized.</response>
        /// <response code="403">Forbidden.</response>

        // POST: api/students
        [Authorize(Policy = "StudentsCreate")]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(StudentResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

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


        /// <summary>
        /// Applies a partial update to a student.
        /// </summary>
        /// <param name="id">Student unique identifier.</param>
        /// <param name="request">Patch data.</param>
        /// <returns>The updated student.</returns>
        /// <response code="200">Student updated successfully.</response>
        /// <response code="400">Invalid patch data.</response>
        /// <response code="404">Student not found.</response>
        /// <response code="401">Unauthorized.</response>
        /// <response code="403">Forbidden.</response>

        // PATCH: api/students/{id}
        [Authorize(Policy = "StudentsUpdate")]
        [HttpPatch("{id:Guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StudentResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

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



        /// <summary>
        /// Changes the course of a student.
        /// </summary>
        /// <param name="id">Student unique identifier.</param>
        /// <param name="newCourse">New course value.</param>
        /// <returns>The updated student.</returns>
        /// <response code="200">Course changed successfully.</response>
        /// <response code="404">Student not found.</response>
        /// <response code="401">Unauthorized.</response>
        /// <response code="403">Forbidden.</response>

        // PUT: api/students/{id}/course
        [Authorize(Policy = "StudentsUpdate")]
        [HttpPut("{id:Guid}/course")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(StudentResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public async Task<ActionResult<StudentResponse>> ChangeCourse(Guid id, [FromBody] Course newCourse) {
            var updatedStudent = await _studentService.ChangeStudentCourseAsync(id, newCourse);
            _logger.LogInformation("Student {StudentId} successfully changed course", id);

            return Ok(updatedStudent);
        }



        /// <summary>
        /// Deletes a student by its unique identifier.
        /// </summary>
        /// <param name="id">Student unique identifier.</param>
        /// <returns>
        /// True if the student was removed; otherwise, false.
        /// </returns>
        /// <response code="200">Student removed successfully.</response>
        /// <response code="404">Student not found.</response>
        /// <response code="401">Unauthorized.</response>
        /// <response code="403">Forbidden.</response>

        [Authorize(Policy = "StudentsDelete")]
        [HttpDelete("{id:Guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(bool))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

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
