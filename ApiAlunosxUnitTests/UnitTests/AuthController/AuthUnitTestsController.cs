using ApiAlunos.Application.Services;
using ApiAlunos.Application.Services.Auth.Interfaces;
using ApiAlunos.Controllers;
using ApiAlunos.Controllers.Auth;
using ApiAlunos.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Moq;

namespace ApiAlunosxUnitTests.UnitTests.Auth
{
    public sealed partial class AuthUnitTestsController
    {
        private readonly AuthController _authController;

        private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
        private readonly Mock<RoleManager<IdentityRole>> _roleManagerMock;
        private readonly Mock<ILogger<AuthController>> _loggerMock;
        private readonly Mock<ITokenService> _tokenServiceMock;

        public AuthUnitTestsController() {
            // UserManager precisa de IUserStore
            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();

            _userManagerMock = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object,
                null, null, null, null, null, null, null, null
            );

            // RoleManager precisa de IRoleStore
            var roleStoreMock = new Mock<IRoleStore<IdentityRole>>();

            _roleManagerMock = new Mock<RoleManager<IdentityRole>>(
                roleStoreMock.Object,
                null, null, null, null
            );

            _loggerMock = new Mock<ILogger<AuthController>>();
            _tokenServiceMock = new Mock<ITokenService>();

            _authController = new AuthController(
                _userManagerMock.Object,
                _roleManagerMock.Object,
                _loggerMock.Object,
                _tokenServiceMock.Object
            );
        }
    }
}
