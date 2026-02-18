using ApiAlunos.Application.DTOs.Students;
using ApiAlunos.Application.Pagination;
using ApiAlunos.Exceptions.InvalidData;
using ApiAlunos.Exceptions.InvalidUse;
using ApiAlunos.Models.Entities;
using ApiAlunos.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Asp.Versioning;
using ApiAlunos.Application.Services.Students.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using ApiAlunos.Application.Services.Cache.Interfaces;
using ApiAlunos.Application.DTOs.Pagination;

namespace ApiAlunos.Controllers.Students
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
        private readonly ICacheService _cache;

        public StudentsController(IStudentService studentService, ILogger<StudentsController> logger, ICacheService cache)
        {
            _studentService = studentService;
            _logger = logger;
            _cache = cache;
        }


        /// <summary>
        /// Retrieves a paginated list of students with optional filtering.
        /// </summary>
        /// <remarks>
        /// You can filter the results by course, age, or name.  
        /// Pagination parameters are optional and default to Page = 1 and PageSize = 10.  
        /// Page numbers must be >= 1. PageSize must be between 1 and 50.
        /// </remarks>
        /// <param name="query">Pagination parameters (page number and page size).</param>
        /// <param name="course">Optional course filter.</param>
        /// <param name="age">Optional age filter.</param>
        /// <param name="name">Optional name filter (partial or full match).</param>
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
         [FromQuery] PageRequestQuery query,      // DTO da API
         [FromQuery] Course? course = null,
         [FromQuery] int? age = null,
         [FromQuery] string? name = null) {
            // Converte DTO para objeto de aplicação
            var pagination = new PageRequest(query.Page, query.PageSize);

            var cacheKey = $"students_page_{pagination.Page}_size_{pagination.PageSize}_course_{course}_age_{age}_name_{name}";

            // Busca do cache ou cria se não existir
            var students = await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                if (course.HasValue)
                    return await _studentService.GetByCourseAsync(course.Value, pagination);
                else if (age.HasValue)
                    return await _studentService.GetByAgeAsync(age.Value, pagination);
                else if (!string.IsNullOrWhiteSpace(name)) {
                    var student = await _studentService.GetByNameAsync(name);
                    if (student == null) throw new StudentNotFoundException();

                    return PagedResult<StudentResponse>.Create(
                        new List<StudentResponse> { student }, 1, 1, 1);
                }
                else
                    return await _studentService.GetAllAsync(pagination);
            }, TimeSpan.FromMinutes(5));

            if (students?.Items == null || students.Items.Count == 0)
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
            var cacheKey = $"student_{id}";

            // Busca do cache ou cria se não existir
            var student = await _cache.GetOrCreateAsync(cacheKey, async () =>
            {
                var s = await _studentService.GetByIdAsync(id);
                if (s == null) throw new StudentNotFoundException();
                return s;
            }, TimeSpan.FromMinutes(10)); // cache individual por 10 minutos

            return Ok(student);
        }


        /// <summary>
        /// Creates a new student.
        /// </summary>
        /// <remarks>
        /// Creates a new student with the specified course.  
        /// The newly created student is cached individually for 10 minutes.  
        /// All related student lists caches are invalidated to reflect the addition.
        /// </remarks>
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

        public async Task<ActionResult<StudentResponse>> Create([FromBody] CreateStudentRequest request, [FromQuery] Course course) {
            if (request == null || !ModelState.IsValid)
                return BadRequest("Invalid student data.");

            // Cria o estudante
            var newStudent = await _studentService.CreateStudentAsync(request, course);
            _logger.LogInformation("Student {StudentId} created successfully", newStudent.Id);

            // Invalida caches de listas para refletir a nova criação
            _cache.RemoveByPrefix("students_page_");

            // Opcional: cache individual do novo estudante
            await _cache.SetAsync($"student_{newStudent.Id}", newStudent, TimeSpan.FromMinutes(10));

            return CreatedAtRoute(
                "GetStudentById",
                new { id = newStudent.Id },
                newStudent
            );
        }


        /// <summary>
        /// Applies a partial update to a student.
        /// </summary>
        /// <remarks>
        /// Updates the specified student with partial data.  
        /// The individual student cache and list caches are invalidated and updated accordingly.  
        /// The updated student is cached for 10 minutes.
        /// </remarks>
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

            // Atualiza o estudante
            var updatedStudent = await _studentService.PatchStudentAsync(id, request);

            // Invalida caches
            _cache.Remove($"student_{id}");       // cache individual
            _cache.RemoveByPrefix("students_page_"); // caches de listas

            // Opcional: atualiza o cache individual com o estudante modificado
            await _cache.SetAsync($"student_{id}", updatedStudent, TimeSpan.FromMinutes(10));

            return Ok(updatedStudent);
        }



        /// <summary>
        /// Changes the course of a student.
        /// </summary>
        /// <remarks>
        /// Updates the course of the specified student.  
        /// The individual student cache and list caches are invalidated and updated.  
        /// The updated student is cached for 10 minutes.
        /// </remarks>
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
            // Atualiza o curso do estudante
            var updatedStudent = await _studentService.ChangeStudentCourseAsync(id, newCourse);
            _logger.LogInformation("Student {StudentId} successfully changed course", id);

            // Invalida cache individual e caches de listas
            _cache.Remove($"student_{id}");
            _cache.RemoveByPrefix("students_page_");

            // Opcional: atualiza o cache individual com o estudante modificado
            await _cache.SetAsync($"student_{id}", updatedStudent, TimeSpan.FromMinutes(10));

            return Ok(updatedStudent);
        }



        /// <summary>
        /// Deletes a student by its unique identifier.
        /// </summary>
        /// /// <remarks>
        /// Removes a student by its unique identifier.  
        /// If the student exists, individual and list caches are invalidated.  
        /// Returns true only if a student was actually removed.
        /// </remarks>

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

                // Invalida cache individual e caches de listas
                _cache.Remove($"student_{id}");
                _cache.RemoveByPrefix("students_page_");

                return Ok(true);
            }
            else {
                _logger.LogWarning("Attempted to remove Student {StudentId} but nothing was affected!", id);
                return NotFound(false);
            }
        }
    }
}
