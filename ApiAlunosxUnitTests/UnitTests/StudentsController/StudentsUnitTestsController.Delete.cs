using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ApiAlunosxUnitTests.UnitTests
{
    public sealed partial class StudentsUnitTestsController
    {

        [Fact]
        public async Task Delete_ShouldReturnOkTrue_WhenStudentIsRemoved() {
            // Arrange
            var id = Guid.NewGuid();

            _studentServiceMock
                .Setup(s => s.RemoveEntityAsync(id))
                .ReturnsAsync(true);

            _cacheMock.Setup(c => c.Remove($"student_{id}")).Verifiable();
            _cacheMock.Setup(c => c.RemoveByPrefix("students_page_")).Verifiable();

            // Act
            var result = await _studentsController.Delete(id);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();

            var okResult = result.Result as OkObjectResult;
            okResult!.Value.Should().Be(true);

            _studentServiceMock.Verify(s => s.RemoveEntityAsync(id), Times.Once);
            _cacheMock.Verify(c => c.Remove($"student_{id}"), Times.Once);
            _cacheMock.Verify(c => c.RemoveByPrefix("students_page_"), Times.Once);
        }



        [Fact]
        public async Task Delete_ShouldReturnNotFoundFalse_WhenStudentDoesNotExist() {
            // Arrange
            var id = Guid.NewGuid();

            _studentServiceMock
                .Setup(s => s.RemoveEntityAsync(id))
                .ReturnsAsync(false);

            // Act
            var result = await _studentsController.Delete(id);

            // Assert
            result.Result.Should().BeOfType<NotFoundObjectResult>();

            var notFoundResult = result.Result as NotFoundObjectResult;
            notFoundResult!.Value.Should().Be(false);

            _studentServiceMock.Verify(s => s.RemoveEntityAsync(id), Times.Once);

            
            _cacheMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
            _cacheMock.Verify(c => c.RemoveByPrefix(It.IsAny<string>()), Times.Never);
        }

    }
}
