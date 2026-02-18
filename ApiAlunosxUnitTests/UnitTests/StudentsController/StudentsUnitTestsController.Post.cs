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

            var course = Course.ComputerScience;

            var createdStudent = new StudentResponse(
                Guid.NewGuid(),
                request.Name,
                20,
                request.Email
            );

            _studentServiceMock
                .Setup(s => s.CreateStudentAsync(request, course))
                .ReturnsAsync(createdStudent);

            // Mock do cache
            _cacheMock.Setup(c => c.RemoveByPrefix("students_page_"));
            _cacheMock.Setup(c => c.SetAsync($"student_{createdStudent.Id}", createdStudent, It.IsAny<TimeSpan>()))
                      .Returns(Task.CompletedTask);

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

            // Verifica chamadas do cache
            _cacheMock.Verify(c => c.RemoveByPrefix("students_page_"), Times.Once);
            _cacheMock.Verify(c => c.SetAsync($"student_{createdStudent.Id}", createdStudent, It.IsAny<TimeSpan>()), Times.Once);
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

            // Cache não deve ser chamado
            _cacheMock.Verify(c => c.RemoveByPrefix(It.IsAny<string>()), Times.Never);
            _cacheMock.Verify(c => c.SetAsync(It.IsAny<string>(), It.IsAny<object>(), It.IsAny<TimeSpan>()), Times.Never);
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

            // Cache não deve ser chamado
            _cacheMock.Verify(c => c.RemoveByPrefix(It.IsAny<string>()), Times.Never);
            _cacheMock.Verify(c => c.SetAsync(It.IsAny<string>(), It.IsAny<object>(), It.IsAny<TimeSpan>()), Times.Never);
        }
    }

}
