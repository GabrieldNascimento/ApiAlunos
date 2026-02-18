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

            // Mock do cache
            _cacheMock.Setup(c => c.Remove($"student_{id}"));
            _cacheMock.Setup(c => c.RemoveByPrefix("students_page_"));
            _cacheMock.Setup(c => c.SetAsync($"student_{id}", updatedStudent, It.IsAny<TimeSpan>()))
                      .Returns(Task.CompletedTask);

            // Act
            var result = await _studentsController.ChangeCourse(id, newCourse);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = result.Result as OkObjectResult;
            okResult!.Value.Should().BeEquivalentTo(updatedStudent);

            _studentServiceMock.Verify(s => s.ChangeStudentCourseAsync(id, newCourse), Times.Once);

            // Verifica chamadas do cache
            _cacheMock.Verify(c => c.Remove($"student_{id}"), Times.Once);
            _cacheMock.Verify(c => c.RemoveByPrefix("students_page_"), Times.Once);
            _cacheMock.Verify(c => c.SetAsync($"student_{id}", updatedStudent, It.IsAny<TimeSpan>()), Times.Once);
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
            Func<Task> act = async () => await _studentsController.ChangeCourse(id, newCourse);

            // Assert
            await act.Should().ThrowAsync<StudentNotFoundException>();

            // Cache não deve ser chamado
            _cacheMock.Verify(c => c.Remove(It.IsAny<string>()), Times.Never);
            _cacheMock.Verify(c => c.RemoveByPrefix(It.IsAny<string>()), Times.Never);
            _cacheMock.Verify(c => c.SetAsync(It.IsAny<string>(), It.IsAny<object>(), It.IsAny<TimeSpan>()), Times.Never);
        }


    }
}
