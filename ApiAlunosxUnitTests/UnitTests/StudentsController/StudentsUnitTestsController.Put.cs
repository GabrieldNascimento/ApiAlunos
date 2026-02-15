using ApiAlunos.Application.DTOs.Students;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ApiAlunos.Exceptions.InvalidUse;
using ApiAlunos.Models.Enums;

namespace ApiAlunosxUnitTests.UnitTests
{
    public sealed partial class StudentsUnitTestsController
    {
        [Fact]
        public async Task ChangeCourse_ShouldReturnOk_WhenCourseIsChanged() {
            // Arrange
            var id = Guid.NewGuid();
            var newCourse = Course.ComputerScience;

            var updatedStudent = new StudentResponse(
                id,
                "John",
                21,
                "john@email.com"
            );

            _studentServiceMock
                .Setup(s => s.ChangeStudentCourseAsync(id, newCourse))
                .ReturnsAsync(updatedStudent);

            // Act
            var result = await _studentsController.ChangeCourse(id, newCourse);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();

            var okResult = result.Result as OkObjectResult;
            okResult!.Value.Should().BeEquivalentTo(updatedStudent);

            _studentServiceMock.Verify(
                s => s.ChangeStudentCourseAsync(id, newCourse),
                Times.Once);
        }


        [Fact]
        public async Task ChangeCourse_ShouldThrowStudentNotFoundException_WhenStudentDoesNotExist() {
            // Arrange
            var id = Guid.NewGuid();
            var newCourse = Course.ComputerScience;

            _studentServiceMock
                .Setup(s => s.ChangeStudentCourseAsync(id, newCourse))
                .ThrowsAsync(new StudentNotFoundException());

            // Act
            Func<Task> act = async () =>
                await _studentsController.ChangeCourse(id, newCourse);

            // Assert
            await act.Should()
                .ThrowAsync<StudentNotFoundException>();
        }

    }
}
