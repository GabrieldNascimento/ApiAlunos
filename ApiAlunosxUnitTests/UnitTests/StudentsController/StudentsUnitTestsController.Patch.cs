using ApiAlunos.Application.DTOs.Students;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ApiAlunos.Exceptions.InvalidUse;

namespace ApiAlunosxUnitTests.UnitTests
{
    public sealed partial class StudentsUnitTestsController
    {
        [Fact]
        public async Task Patch_ShouldReturnOk_WhenRequestIsValid() {
            // Arrange
            var id = Guid.NewGuid();

            var request = new PatchStudentRequest(
                Name: "Updated Name",
                DateOfBirth: new DateTime(2003, 5, 10),
                Email: "updated@email.com"
            );

            var updatedStudent = new StudentResponse(
                id,
                request.Name!,
                21,
                request.Email!
            );

            _studentServiceMock
                .Setup(s => s.PatchStudentAsync(id, request))
                .ReturnsAsync(updatedStudent);

            // Act
            var result = await _studentsController.Patch(id, request);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();

            var okResult = result.Result as OkObjectResult;
            okResult!.Value.Should().BeEquivalentTo(updatedStudent);

            _studentServiceMock.Verify(
                s => s.PatchStudentAsync(id, request),
                Times.Once);
        }


        [Fact]
        public async Task Patch_ShouldReturnBadRequest_WhenRequestIsNull() {
            // Arrange
            var id = Guid.NewGuid();
            PatchStudentRequest request = null!;

            // Act
            var result = await _studentsController.Patch(id, request);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();

            var badRequest = result.Result as BadRequestObjectResult;
            badRequest!.Value.Should().Be("Invalid patch data.");

            _studentServiceMock.Verify(
                s => s.PatchStudentAsync(It.IsAny<Guid>(), It.IsAny<PatchStudentRequest>()),
                Times.Never);
        }


        [Fact]
        public async Task Patch_ShouldReturnBadRequest_WhenModelStateIsInvalid() {
            // Arrange
            var id = Guid.NewGuid();

            var request = new PatchStudentRequest(
                Name: "",
                DateOfBirth: null,
                Email: "invalid"
            );

            _studentsController.ModelState
                .AddModelError("Name", "Invalid");

            // Act
            var result = await _studentsController.Patch(id, request);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();

            var badRequest = result.Result as BadRequestObjectResult;
            badRequest!.Value.Should().Be("Invalid patch data.");

            _studentServiceMock.Verify(
                s => s.PatchStudentAsync(It.IsAny<Guid>(), It.IsAny<PatchStudentRequest>()),
                Times.Never);
        }


        [Fact]
        public async Task Patch_ShouldThrowStudentNotFoundException_WhenStudentDoesNotExist() {
            // Arrange
            var id = Guid.NewGuid();

            var request = new PatchStudentRequest(
                Name: "Name",
                DateOfBirth: null,
                Email: null
            );

            _studentServiceMock
                .Setup(s => s.PatchStudentAsync(id, request))
                .ThrowsAsync(new StudentNotFoundException());

            // Act
            Func<Task> act = async () =>
                await _studentsController.Patch(id, request);

            // Assert
            await act.Should()
                .ThrowAsync<StudentNotFoundException>();
        }

    }
}
