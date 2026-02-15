using ApiAlunos.Application.DTOs.Students;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ApiAlunos.Models.Enums;

namespace ApiAlunosxUnitTests.UnitTests
{
    public sealed partial class StudentsUnitTestsController
    {
        [Fact]
        public async Task Create_ShouldReturnCreatedAtRoute_WhenRequestIsValid() {
            // Arrange
            var request = new CreateStudentRequest(
                "John",
                new DateTime(2004, 1, 10),
                "john@email.com"
            );

            var course = Course.ComputerScience; // ajuste para seu enum

            var createdStudent = new StudentResponse(
                Guid.NewGuid(),
                request.Name,
                20, // se sua idade é calculada no service
                request.Email
            );

            _studentServiceMock
                .Setup(s => s.CreateStudentAsync(request, course))
                .ReturnsAsync(createdStudent);

            // Act
            var result = await _studentsController.Create(request, course);

            // Assert
            result.Result.Should().BeOfType<CreatedAtRouteResult>();

            var createdResult = result.Result as CreatedAtRouteResult;

            createdResult!.RouteName.Should().Be("GetStudentById");
            createdResult.RouteValues!["id"].Should().Be(createdStudent.Id);
            createdResult.Value.Should().BeEquivalentTo(createdStudent);

            _studentServiceMock.Verify(
                s => s.CreateStudentAsync(request, course),
                Times.Once);
        }

        [Fact]
        public async Task Create_ShouldReturnBadRequest_WhenModelStateIsInvalid() {
            // Arrange
            var request = new CreateStudentRequest(
                "",
                DateTime.MinValue,
                "invalid-email"
            );

            _studentsController.ModelState
                .AddModelError("Name", "Required");

            var course = Course.ComputerScience;

            // Act
            var result = await _studentsController.Create(request, course);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();

            var badRequest = result.Result as BadRequestObjectResult;
            badRequest!.Value.Should().Be("Invalid student data.");

            _studentServiceMock.Verify(
                s => s.CreateStudentAsync(It.IsAny<CreateStudentRequest>(), It.IsAny<Course>()),
                Times.Never);
        }

        [Fact]
        public async Task Create_ShouldReturnBadRequest_WhenRequestIsNull() {
            // Arrange
            CreateStudentRequest request = null!;
            var course = Course.ComputerScience;

            // Act
            var result = await _studentsController.Create(request, course);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();

            _studentServiceMock.Verify(
                s => s.CreateStudentAsync(It.IsAny<CreateStudentRequest>(), It.IsAny<Course>()),
                Times.Never);
        }


    }
}
