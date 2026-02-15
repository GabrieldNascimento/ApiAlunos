using ApiAlunos.Application.DTOs.Students;
using ApiAlunos.Application.Pagination;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ApiAlunos.Exceptions.InvalidUse;
using ApiAlunos.Models.Enums;

namespace ApiAlunosxUnitTests.UnitTests
{
    public sealed partial class StudentsUnitTestsController
    {
        

        //GetAll

        [Fact]
        public async Task GetAll_ShouldReturnOk_WhenStudentsExist() {
            // Arrange
            var pagination = new PageRequest(1, 10);

            var students = new List<StudentResponse>
    {
        new StudentResponse(Guid.NewGuid(), "John", 20, "john@email.com"),
        new StudentResponse(Guid.NewGuid(), "Mary", 22, "mary@email.com")
    };

            var pagedResult = PagedResult<StudentResponse>.Create(
                students, students.Count, 1, 10);

            _studentServiceMock
                .Setup(s => s.GetAllAsync(pagination))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _studentsController.GetAll(pagination);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();

            var okResult = result.Result as OkObjectResult;
            okResult!.Value.Should().BeEquivalentTo(pagedResult);
        }


        [Fact]
        public async Task GetAll_ShouldThrowStudentNotFoundException_WhenNoStudentsExist() {
            // Arrange
            var pagination = new PageRequest(1, 10);

            var emptyResult = PagedResult<StudentResponse>.Create(
                new List<StudentResponse>(), 0, 1, 10);

            _studentServiceMock
                .Setup(s => s.GetAllAsync(pagination))
                .ReturnsAsync(emptyResult);

            // Act
            Func<Task> act = async () =>
                await _studentsController.GetAll(pagination);

            // Assert
            await act.Should()
                .ThrowAsync<StudentNotFoundException>();
        }



        [Fact]
        public async Task GetAll_ShouldReturnOk_WhenFilteringByCourse() {
            // Arrange
            var pagination = new PageRequest(1, 10);
            var course = Course.Math;

            var students = new List<StudentResponse>
    {
        new StudentResponse(Guid.NewGuid(), "John", 20, "john@email.com")
    };

            var pagedResult = PagedResult<StudentResponse>.Create(
                students, students.Count, 1, 10);

            _studentServiceMock
                .Setup(s => s.GetByCourseAsync(course, pagination))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _studentsController.GetAll(pagination, course);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();

            var okResult = result.Result as OkObjectResult;
            okResult!.Value.Should().BeEquivalentTo(pagedResult);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOk_WhenFilteringByName() {
            // Arrange
            var pagination = new PageRequest(1, 10);
            var name = "John";

            var student = new StudentResponse(
                Guid.NewGuid(),
                "John",
                20,
                "john@email.com"
            );

            _studentServiceMock
                .Setup(s => s.GetByNameAsync(name))
                .ReturnsAsync(student);

            // Act
            var result = await _studentsController
                .GetAll(pagination, null, null, name);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();

            var okResult = result.Result as OkObjectResult;

            var expectedPaged = PagedResult<StudentResponse>.Create(
                new List<StudentResponse> { student }, 1, 1, 1);

            okResult!.Value.Should().BeEquivalentTo(expectedPaged);
        }


        [Fact]
        public async Task GetAll_ShouldThrowStudentNotFoundException_WhenNameDoesNotExist() {
            // Arrange
            var pagination = new PageRequest(1, 10);
            var name = "Unknown";

            _studentServiceMock
                .Setup(s => s.GetByNameAsync(name))
                .ReturnsAsync((StudentResponse?)null);

            // Act
            Func<Task> act = async () =>
                await _studentsController
                    .GetAll(pagination, null, null, name);

            // Assert
            await act.Should()
                .ThrowAsync<StudentNotFoundException>();
        }


        //GetById

        [Fact]
        public async Task GetById_ShouldReturnOk_WhenStudentExists() {
            // Arrange
            var id = Guid.NewGuid();

            var student = new StudentResponse(
                id,
                "John",
                20,
                "john@email.com"
            );

            _studentServiceMock
                .Setup(s => s.GetByIdAsync(id))
                .ReturnsAsync(student);

            // Act
            var result = await _studentsController.GetById(id);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();

            var okResult = result.Result as OkObjectResult;
            okResult!.Value.Should().BeEquivalentTo(student);

            _studentServiceMock.Verify(
                s => s.GetByIdAsync(id),
                Times.Once);
        }


        [Fact]
        public async Task GetById_ShouldThrowStudentNotFoundException_WhenStudentDoesNotExist() {
            // Arrange
            var id = Guid.NewGuid();

            _studentServiceMock
                .Setup(s => s.GetByIdAsync(id))
                .ReturnsAsync((StudentResponse?)null);

            // Act
            Func<Task> act = async () =>
                await _studentsController.GetById(id);

            // Assert
            await act.Should()
                .ThrowAsync<StudentNotFoundException>();

            _studentServiceMock.Verify(
                s => s.GetByIdAsync(id),
                Times.Once);
        }
    }
}
