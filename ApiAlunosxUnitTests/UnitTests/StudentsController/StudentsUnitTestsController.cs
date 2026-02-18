using ApiAlunos.Application.DTOs.Students;
using ApiAlunos.Application.Pagination;
using ApiAlunos.Application.Services.Cache.Interfaces;
using ApiAlunos.Application.Services.Students.Interfaces;
using ApiAlunos.Controllers.Students;
using Microsoft.Extensions.Logging;
using Moq;


namespace ApiAlunosxUnitTests.UnitTests
{
    public sealed partial class StudentsUnitTestsController
    {
        private readonly StudentsController _studentsController;
        private readonly Mock<IStudentService> _studentServiceMock;
        private readonly Mock<ILogger<StudentsController>> _loggerMock;
        private readonly Mock<ICacheService> _cacheMock;

        public StudentsUnitTestsController() {
            _studentServiceMock = new Mock<IStudentService>();
            _loggerMock = new Mock<ILogger<StudentsController>>();
            _cacheMock = new Mock<ICacheService>();
            
            _cacheMock
             .Setup(c => c.GetOrCreateAsync(
                 It.IsAny<string>(),
                 It.IsAny<Func<Task<PagedResult<StudentResponse>>>>(),
                 It.IsAny<TimeSpan>()))
             .Returns((string key, Func<Task<PagedResult<StudentResponse>>> factory, TimeSpan ttl) => factory());

            _cacheMock
                .Setup(c => c.GetOrCreateAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<Task<StudentResponse>>>(),
                    It.IsAny<TimeSpan>()))
                .Returns((string key, Func<Task<StudentResponse>> factory, TimeSpan ttl) => factory());


            _studentsController = new StudentsController(
                _studentServiceMock.Object,
                _loggerMock.Object,
                _cacheMock.Object
            );
        }
    }


}
