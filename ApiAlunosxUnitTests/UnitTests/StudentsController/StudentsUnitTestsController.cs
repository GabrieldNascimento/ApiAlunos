using ApiAlunos.Application.Services;
using ApiAlunos.Controllers;
using Microsoft.Extensions.Logging;
using Moq;


namespace ApiAlunosxUnitTests.UnitTests
{
    public sealed partial class StudentsUnitTestsController
    {
        private readonly StudentsController _studentsController;
        private readonly Mock<IStudentService> _studentServiceMock;
        private readonly Mock<ILogger<StudentsController>> _loggerMock;

        public StudentsUnitTestsController() {
            _studentServiceMock = new Mock<IStudentService>();
            _loggerMock = new Mock<ILogger<StudentsController>>();

            _studentsController = new StudentsController(
                _studentServiceMock.Object,
                _loggerMock.Object
            );
        }

    }

}
