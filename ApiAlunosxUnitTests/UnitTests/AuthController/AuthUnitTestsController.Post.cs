using ApiAlunos.Application.DTOs.Auth;
using ApiAlunos.Controllers.Auth;
using ApiAlunos.Models.Entities;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace ApiAlunosxUnitTests.UnitTests.Auth
{
    public sealed partial class AuthUnitTestsController
    {
        //---------
        //Login
        //---------

        [Fact]
        public async Task Login_ShouldReturnOkWithTokens_WhenCredentialsAreValid() {
            // Arrange
            var loginModel = new LoginModel
            {
                LoginName = "john.doe",
                Password = "P@ssw0rd123"
            };

            var user = new ApplicationUser
            {
                UserName = "john.doe",
                Email = "john@email.com"
            };

            var expectedAccessToken = "fake-jwt-token";
            var expectedRefreshToken = "fake-refresh-token";
            var expectedExpiration = DateTime.UtcNow.AddMinutes(30);

            _userManagerMock
                .Setup(x => x.FindByNameAsync(loginModel.LoginName))
                .ReturnsAsync(user);

            _userManagerMock
                .Setup(x => x.CheckPasswordAsync(user, loginModel.Password))
                .ReturnsAsync(true);

            _userManagerMock
                .Setup(x => x.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Admin" });
            _tokenServiceMock
            .Setup(x => x.GenerateAccessToken(It.IsAny<IEnumerable<Claim>>()))
            .Returns((expectedAccessToken, expectedExpiration));
        

            _tokenServiceMock
                .Setup(x => x.GenerateRefreshToken())
            .Returns(expectedRefreshToken);

            _userManagerMock
                .Setup(x => x.UpdateAsync(user))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _authController.Login(loginModel);

            // Assert
            result.Should().BeOfType<OkObjectResult>();

            var okResult = result as OkObjectResult;
            okResult!.Value.Should().NotBeNull();

            dynamic response = okResult.Value!;

            ((string)response.Token).Should().Be(expectedAccessToken);
            ((string)response.RefreshToken).Should().Be(expectedRefreshToken);
            ((DateTime)response.Expiration).Should().Be(expectedExpiration);
        }


        [Fact]
        public async Task Login_ShouldReturnUnauthorized_WhenUserDoesNotExist() {
            // Arrange
            var loginModel = new LoginModel
            {
                LoginName = "invalid.user",
                Password = "wrongPassword"
            };

            _userManagerMock
                .Setup(x => x.FindByNameAsync(loginModel.LoginName))
                .ReturnsAsync((ApplicationUser?)null);

            // Act
            var result = await _authController.Login(loginModel);

            // Assert
            result.Should().BeOfType<UnauthorizedObjectResult>();
        }


        [Fact]
        public async Task Login_ShouldReturnUnauthorized_WhenPasswordIsInvalid() {
            // Arrange
            var loginModel = new LoginModel
            {
                LoginName = "john.doe",
                Password = "wrongPassword"
            };

            var user = new ApplicationUser
            {
                UserName = "john.doe",
                Email = "john@email.com"
            };

            _userManagerMock
                .Setup(x => x.FindByNameAsync(loginModel.LoginName))
                .ReturnsAsync(user);

            _userManagerMock
                .Setup(x => x.CheckPasswordAsync(user, loginModel.Password))
                .ReturnsAsync(false);

            // Act
            var result = await _authController.Login(loginModel);

            // Assert
            result.Should().BeOfType<UnauthorizedObjectResult>();
        }
        //-------------
        // Register
        //------------

        [Fact]
        public async Task Register_ShouldReturnBadRequest_WhenUserAlreadyExists() {
            // Arrange
            var registerModel = new RegisterModel
            {
                UserName = "john.doe",
                Email = "john@email.com",
                Password = "P@ssw0rd123"
            };

            var existingUser = new ApplicationUser
            {
                UserName = "john.doe"
            };

            _userManagerMock
                .Setup(x => x.FindByNameAsync(registerModel.UserName))
                .ReturnsAsync(existingUser);

            // Act
            var result = await _authController.Register(registerModel);

            // Assert
            result.Should().BeOfType<ObjectResult>();

            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);

            objectResult.Value.Should().BeEquivalentTo(new Response
            {
                Status = "Error",
                Message = "User already exists!"
            });
        }


        [Fact]
        public async Task Register_ShouldReturnInternalServerError_WhenCreationFails() {
            // Arrange
            var registerModel = new RegisterModel
            {
                UserName = "john.doe",
                Email = "john@email.com",
                Password = "P@ssw0rd123"
            };

            _userManagerMock
                .Setup(x => x.FindByNameAsync(registerModel.UserName))
                .ReturnsAsync((ApplicationUser?)null);

            _userManagerMock
                .Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), registerModel.Password))
                .ReturnsAsync(IdentityResult.Failed());

            // Act
            var result = await _authController.Register(registerModel);

            // Assert
            result.Should().BeOfType<ObjectResult>();

            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);

            objectResult.Value.Should().BeEquivalentTo(new Response
            {
                Status = "Error",
                Message = "User creation failed!"
            });
        }


        [Fact]
        public async Task Register_ShouldReturnOk_WhenUserIsCreatedSuccessfully() {
            // Arrange
            var registerModel = new RegisterModel
            {
                UserName = "john.doe",
                Email = "john@email.com",
                Password = "P@ssw0rd123"
            };

            _userManagerMock
                .Setup(x => x.FindByNameAsync(registerModel.UserName))
                .ReturnsAsync((ApplicationUser?)null);

            _userManagerMock
                .Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), registerModel.Password))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _authController.Register(registerModel);

            // Assert
            result.Should().BeOfType<OkObjectResult>();

            var okResult = result as OkObjectResult;

            okResult!.Value.Should().BeEquivalentTo(new Response
            {
                Status = "Success",
                Message = "User created successfully!"
            });
        }

        //---------------
        // RefreshToken
        //---------------

        [Fact]
        public async Task RefreshToken_ShouldReturnBadRequest_WhenTokenModelIsNull() {
            // Act
            var result = await _authController.RefreshToken(null!);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }


        [Fact]
        public async Task RefreshToken_ShouldReturnBadRequest_WhenPrincipalIsNull() {
            // Arrange
            var tokenModel = new TokenModel
            {
                AccessToken = "expired-token",
                RefreshToken = "refresh-token"
            };

            _tokenServiceMock
                .Setup(x => x.GetFromExpiredToken(tokenModel.AccessToken))
                .Returns((ClaimsPrincipal?)null);

            // Act
            var result = await _authController.RefreshToken(tokenModel);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        [Fact]
        public async Task RefreshToken_ShouldReturnBadRequest_WhenRefreshTokenIsInvalid() {
            // Arrange
            var tokenModel = new TokenModel
            {
                AccessToken = "expired-token",
                RefreshToken = "invalid-refresh-token"
            };

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, "john.doe")
    };

            var principal = new ClaimsPrincipal(
                new ClaimsIdentity(claims, "TestAuthType"));

            var user = new ApplicationUser
            {
                UserName = "john.doe",
                RefreshToken = "valid-refresh-token",
                RefreshTokenExpiryTime = DateTime.UtcNow.AddMinutes(10)
            };

            _tokenServiceMock
                .Setup(x => x.GetFromExpiredToken(tokenModel.AccessToken))
                .Returns(principal);

            _userManagerMock
                .Setup(x => x.FindByNameAsync("john.doe"))
                .ReturnsAsync(user);

            // Act
            var result = await _authController.RefreshToken(tokenModel);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        //---------
        // Revoke
        //---------
        [Fact]
        public async Task Revoke_ShouldReturnNotFound_WhenUserDoesNotExist() {
            // Arrange
            var username = "invalid.user";

            _userManagerMock
                .Setup(x => x.FindByNameAsync(username))
                .ReturnsAsync((ApplicationUser?)null);

            // Act
            var result = await _authController.Revoke(username);

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();

            var notFoundResult = result as NotFoundObjectResult;
            notFoundResult!.Value.Should().Be("Invalid UserName");
        }


        [Fact]
        public async Task Revoke_ShouldReturnNoContent_WhenUserExists() {
            // Arrange
            var username = "john.doe";

            var user = new ApplicationUser
            {
                UserName = username,
                RefreshToken = "some-refresh-token"
            };

            _userManagerMock
                .Setup(x => x.FindByNameAsync(username))
                .ReturnsAsync(user);

            _userManagerMock
                .Setup(x => x.UpdateAsync(user))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _authController.Revoke(username);

            // Assert
            result.Should().BeOfType<NoContentResult>();

            user.RefreshToken.Should().BeNull();

            _userManagerMock.Verify(
                x => x.UpdateAsync(user),
                Times.Once);
        }


        //-----------
        // CreateRole
        //-----------
        [Fact]
        public async Task CreateRole_ShouldReturnBadRequest_WhenRoleAlreadyExists() {
            // Arrange
            var roleName = "Admin";

            _roleManagerMock
                .Setup(x => x.RoleExistsAsync(roleName))
                .ReturnsAsync(true);

            // Act
            var result = await _authController.CreateRole(roleName);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();

            var badRequest = result as BadRequestObjectResult;
            badRequest!.Value.Should().BeEquivalentTo(new Response
            {
                Status = "Error",
                Message = "The role already exists"
            });

            _roleManagerMock.Verify(x => x.CreateAsync(It.IsAny<IdentityRole>()), Times.Never);
        }


        [Fact]
        public async Task CreateRole_ShouldReturnInternalServerError_WhenCreationFails() {
            // Arrange
            var roleName = "Admin";

            _roleManagerMock
                .Setup(x => x.RoleExistsAsync(roleName))
                .ReturnsAsync(false);

            _roleManagerMock
                .Setup(x => x.CreateAsync(It.IsAny<IdentityRole>()))
                .ReturnsAsync(IdentityResult.Failed());

            // Act
            var result = await _authController.CreateRole(roleName);

            // Assert
            result.Should().BeOfType<ObjectResult>();

            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        }


        [Fact]
        public async Task CreateRole_ShouldReturnOk_WhenRoleCreatedSuccessfully() {
            // Arrange
            var roleName = "Admin";

            _roleManagerMock
                .Setup(x => x.RoleExistsAsync(roleName))
                .ReturnsAsync(false);

            _roleManagerMock
                .Setup(x => x.CreateAsync(It.IsAny<IdentityRole>()))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _authController.CreateRole(roleName);

            // Assert
            result.Should().BeOfType<OkObjectResult>();

            var okResult = result as OkObjectResult;

            okResult!.Value.Should().BeEquivalentTo(new Response
            {
                Status = "Success",
                Message = $"Role {roleName} added successfully"
            });

            _roleManagerMock.Verify(
                x => x.CreateAsync(It.Is<IdentityRole>(r => r.Name == roleName)),
                Times.Once);
        }

        //-----------------
        // Add User To Role
        //-----------------

        [Fact]
        public async Task AddUserToRole_ShouldReturnNotFound_WhenUserDoesNotExist() {
            // Arrange
            var email = "invalid@email.com";
            var roleName = "Admin";

            _userManagerMock
                .Setup(x => x.FindByEmailAsync(email))
                .ReturnsAsync((ApplicationUser?)null);

            // Act
            var result = await _authController.AddUserToRole(email, roleName);

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();

            var notFound = result as NotFoundObjectResult;
            notFound!.Value.Should().BeEquivalentTo(new Response
            {
                Status = "Error",
                Message = "The user or role does not exist"
            });

            _userManagerMock.Verify(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
        }


        [Fact]
        public async Task AddUserToRole_ShouldReturnInternalServerError_WhenAddFails() {
            // Arrange
            var email = "user@email.com";
            var roleName = "Admin";

            var user = new ApplicationUser { Email = email };

            _userManagerMock
                .Setup(x => x.FindByEmailAsync(email))
                .ReturnsAsync(user);

            _roleManagerMock
                .Setup(x => x.RoleExistsAsync(roleName))
                .ReturnsAsync(true);

            _userManagerMock
                .Setup(x => x.AddToRoleAsync(user, roleName))
                .ReturnsAsync(IdentityResult.Failed());

            // Act
            var result = await _authController.AddUserToRole(email, roleName);

            // Assert
            result.Should().BeOfType<ObjectResult>();

            var objectResult = result as ObjectResult;
            objectResult!.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
        }


        [Fact]
        public async Task AddUserToRole_ShouldReturnOk_WhenRoleAssignedSuccessfully() {
            // Arrange
            var email = "user@email.com";
            var roleName = "Admin";

            var user = new ApplicationUser { Email = email };

            _userManagerMock
                .Setup(x => x.FindByEmailAsync(email))
                .ReturnsAsync(user);

            _roleManagerMock
                .Setup(x => x.RoleExistsAsync(roleName))
                .ReturnsAsync(true);

            _userManagerMock
                .Setup(x => x.AddToRoleAsync(user, roleName))
                .ReturnsAsync(IdentityResult.Success);

            // Act
            var result = await _authController.AddUserToRole(email, roleName);

            // Assert
            result.Should().BeOfType<OkObjectResult>();

            var okResult = result as OkObjectResult;

            okResult!.Value.Should().BeEquivalentTo(new Response
            {
                Status = "Success",
                Message = $"The user has been assigned the role {roleName}"
            });

            _userManagerMock.Verify(
                x => x.AddToRoleAsync(user, roleName),
                Times.Once);
        }


    }
}
