using ApiAlunos.Application.DTOs.Students;
using ApiAlunos.Application.Pagination;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ApiAlunos.Exceptions.InvalidUse;
using ApiAlunos.Models.Enums;
using ApiAlunos.Application.DTOs.Pagination;

namespace ApiAlunosxUnitTests.UnitTests
{
    public sealed partial class StudentsUnitTestsController
    {
        //GetAll
        [Fact]
        public async Task GetAll_ShouldReturnOk_WhenStudentsExist() {
            // Arrange
            var queryDto = new PageRequestQuery { Page = 1, PageSize = 10 };
            var pagination = new PageRequest(queryDto.Page, queryDto.PageSize);

            var students = new List<StudentResponse>
    {
        new StudentResponse(Guid.NewGuid(), "John", 20, "john@email.com"),
        new StudentResponse(Guid.NewGuid(), "Mary", 22, "mary@email.com")
    };

            var pagedResult = PagedResult<StudentResponse>.Create(students, students.Count, 1, 10);

            // Mock do serviço normalmente
            _studentServiceMock
                .Setup(s => s.GetAllAsync(pagination))
                .ReturnsAsync(pagedResult);

            // Mock do cache para chamar a factory e retornar o resultado do serviço
            _cacheMock
                .Setup(c => c.GetOrCreateAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<Task<PagedResult<StudentResponse>>>>(),
                    It.IsAny<TimeSpan>()))
                .Returns<string, Func<Task<PagedResult<StudentResponse>>>, TimeSpan>(
                    (key, factory, ttl) => factory());

            // Act
            var result = await _studentsController.GetAll(queryDto);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = result.Result as OkObjectResult;
            okResult!.Value.Should().BeEquivalentTo(pagedResult);
        }



        [Fact]
        public async Task GetAll_ShouldThrowStudentNotFoundException_WhenNoStudentsExist() {
            // Arrange
            var queryDto = new PageRequestQuery { Page = 1, PageSize = 10 };
            var pagination = new PageRequest(queryDto.Page, queryDto.PageSize);

            var emptyResult = PagedResult<StudentResponse>.Create(
                new List<StudentResponse>(), 0, 1, 10);

            _studentServiceMock
                .Setup(s => s.GetAllAsync(pagination))
                .ReturnsAsync(emptyResult);

            // Mock do cache para chamar a factory
            _cacheMock
                .Setup(c => c.GetOrCreateAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<Task<PagedResult<StudentResponse>>>>(),
                    It.IsAny<TimeSpan>()))
                .Returns<string, Func<Task<PagedResult<StudentResponse>>>, TimeSpan>(
                    (key, factory, ttl) => factory());

            // Act
            Func<Task> act = async () => await _studentsController.GetAll(queryDto);

            // Assert
            await act.Should()
                .ThrowAsync<StudentNotFoundException>();
        }




        [Fact]
        public async Task GetAll_ShouldReturnOk_WhenFilteringByCourse() {
            // Arrange
            var queryDto = new PageRequestQuery { Page = 1, PageSize = 10 };
            var pagination = new PageRequest(queryDto.Page, queryDto.PageSize);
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

            // Mock do cache para chamar a factory
            _cacheMock
                .Setup(c => c.GetOrCreateAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<Task<PagedResult<StudentResponse>>>>(),
                    It.IsAny<TimeSpan>()))
                .Returns<string, Func<Task<PagedResult<StudentResponse>>>, TimeSpan>(
                    (key, factory, ttl) => factory());

            // Act
            var result = await _studentsController.GetAll(queryDto, course);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = result.Result as OkObjectResult;
            okResult!.Value.Should().BeEquivalentTo(pagedResult);
        }


        [Fact]
        public async Task GetAll_ShouldReturnOk_WhenFilteringByName() {
            // Arrange
            var queryDto = new PageRequestQuery { Page = 1, PageSize = 10 };
            var pagination = new PageRequest(queryDto.Page, queryDto.PageSize);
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

            // Mock do cache para chamar a factory
            _cacheMock
                .Setup(c => c.GetOrCreateAsync(
                    It.IsAny<string>(),
                    It.IsAny<Func<Task<PagedResult<StudentResponse>>>>(),
                    It.IsAny<TimeSpan>()))
                .Returns<string, Func<Task<PagedResult<StudentResponse>>>, TimeSpan>(
                    (key, factory, ttl) => factory());

            // Act
            var result = await _studentsController.GetAll(queryDto, null, null, name);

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
            var queryDto = new PageRequestQuery { Page = 1, PageSize = 10 };
            var pagination = new PageRequest(queryDto.Page, queryDto.PageSize);
            var name = "Unknown";

            _studentServiceMock
                .Setup(s => s.GetByNameAsync(name))
                .ReturnsAsync((StudentResponse?)null);

            // Act
            Func<Task> act = async () =>
                await _studentsController.GetAll(queryDto, null, null, name);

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

            var cacheKey = $"student_{id}";

            // Mock do cache para retornar o student
            _cacheMock
                .Setup(c => c.GetOrCreateAsync(
                    cacheKey,
                    It.IsAny<Func<Task<StudentResponse>>>(),
                    It.IsAny<TimeSpan>()))
                .Returns((string key, Func<Task<StudentResponse>> factory, TimeSpan ttl) => factory());

            // Act
            var result = await _studentsController.GetById(id);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = result.Result as OkObjectResult;
            okResult!.Value.Should().BeEquivalentTo(student);
        }

        [Fact]
        public async Task GetById_ShouldThrowStudentNotFoundException_WhenStudentDoesNotExist() {
            // Arrange
            var id = Guid.NewGuid();

            var cacheKey = $"student_{id}";

            // Mock do cache para retornar uma função que lança exceção
            _cacheMock
                .Setup(c => c.GetOrCreateAsync(
                    cacheKey,
                    It.IsAny<Func<Task<StudentResponse>>>(),
                    It.IsAny<TimeSpan>()))
                .Returns<string, Func<Task<StudentResponse>>, TimeSpan>(async (key, factory, ttl) => await factory());

            // Act
            Func<Task> act = async () => await _studentsController.GetById(id);

            // Assert
            await act.Should().ThrowAsync<StudentNotFoundException>();
        }
    }
}
