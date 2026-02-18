using ApiAlunos.Application.DTOs.Auth;
using ApiAlunos.Application.Services.Auth.Interfaces;
using ApiAlunos.Authorization;
using ApiAlunos.Models.Entities;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ApiAlunos.Controllers.Auth
{
    /// <summary>
    /// Handles authentication, authorization, token management,
    /// and role administration operations.
    /// </summary>
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0", Deprecated = false)]
    [ApiController]
    [Authorize]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<AuthController> _logger;
        private readonly ITokenService _tokenService;


        public AuthController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<AuthController> logger,
            ITokenService tokenService) {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
            _tokenService = tokenService;
        }




        /// <summary>
        /// Authenticates a user and generates access and refresh tokens.
        /// </summary>
        /// <param name="loginModel">User login credentials.</param>
        /// <returns>
        /// Returns JWT access token, refresh token, and expiration date if authentication succeeds.
        /// </returns>
        /// <response code="200">Authentication successful.</response>
        /// <response code="401">Invalid login credentials.</response>

        [EnableRateLimiting("AuthLimit")]
        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Login([FromBody] LoginModel loginModel) 
        {
            var user = await _userManager.FindByNameAsync(loginModel.LoginName!);

            if (user is null || !await _userManager.CheckPasswordAsync(user, loginModel.Password!)) {
                _logger.LogWarning("Failed login attempt for {LoginName}", loginModel.LoginName);
                return Unauthorized("Invalid login credentials");
            }

            var userRoles = await _userManager.GetRolesAsync(user);

            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var role in userRoles) {
                // role no JWT
                authClaims.Add(new Claim(ClaimTypes.Role, role));

                // permissions baseadas na role
                if (RolePermissionMap.Map.TryGetValue(role, out var permissions)) {
                    foreach (var permission in permissions) {
                        authClaims.Add(new Claim("permission", permission));
                    }
                }
            }

            var (accessToken, expiration) = _tokenService.GenerateAccessToken(authClaims);
            var refreshToken = _tokenService.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddMinutes(60);

            await _userManager.UpdateAsync(user);

            _logger.LogInformation("User {LoginName} logged in successfully", loginModel.LoginName);

            return Ok(new
            {
                Token = accessToken,
                RefreshToken = refreshToken,
                Expiration = expiration
            });
        }




        /// <summary>
        /// Registers a new user in the system.
        /// </summary>
        /// <param name="registerModel">User registration data.</param>
        /// <returns>
        /// Success message if user creation succeeds.
        /// </returns>
        /// <response code="200">User created successfully.</response>
        /// <response code="500">Creation failed.</response>
        /// <response code="400">User already exists.</response>

        [EnableRateLimiting("AuthLimit")]
        [AllowAnonymous]
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Register([FromBody] RegisterModel registerModel) 
        {
            var userExists = await _userManager.FindByNameAsync(registerModel.UserName!);
            if (userExists != null) {
                _logger.LogWarning("Attempt to register already existing user {UserName}", registerModel.UserName);
                return StatusCode(StatusCodes.Status400BadRequest,
                    new Response { Status = "Error", Message = "User already exists!" });
            }

            var user = new ApplicationUser
            {
                Email = registerModel.Email,
                SecurityStamp = Guid.NewGuid().ToString(),
                UserName = registerModel.UserName,
            };

            var result = await _userManager.CreateAsync(user, registerModel.Password!);

            if (!result.Succeeded) {
                _logger.LogError("Failed to create user {UserName}", registerModel.UserName);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new Response { Status = "Error", Message = "User creation failed!" });
            }

            _logger.LogInformation("User {UserName} registered successfully", registerModel.UserName);

            return Ok(new Response { Status = "Success", Message = "User created successfully!" });
        }




        /// <summary>
        /// Generates a new access token using a valid refresh token.
        /// </summary>
        /// <param name="tokenModel">Expired access token and valid refresh token.</param>
        /// <returns>
        /// Returns a new access token, refresh token, and expiration date.
        /// </returns>
        /// <response code="200">Token refreshed successfully.</response>
        /// <response code="400">Invalid or expired token.</response>
        
        [EnableRateLimiting("AuthLimit")]
        [AllowAnonymous]
        [HttpPost("refresh-token")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RefreshToken(TokenModel tokenModel) {
            if (tokenModel is null) {
                _logger.LogWarning("Null token model received for refresh");
                return BadRequest("Invalid client request");
            }

            var principal = _tokenService.GetFromExpiredToken(tokenModel.AccessToken!);

            if (principal is null) {
                _logger.LogWarning("Invalid access token for refresh");
                return BadRequest("Invalid Access/Refresh Token");
            }

            string username = principal.Identity!.Name!;
            var user = await _userManager.FindByNameAsync(username);

            if (user is null || user.RefreshToken != tokenModel.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow) {
                _logger.LogWarning("Invalid refresh token attempt for {UserName}", username);
                return BadRequest("Invalid Access/Refresh token");
            }

            var (newAccessToken, expiration) = _tokenService.GenerateAccessToken(principal.Claims.ToList());
            var newRefreshToken = _tokenService.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddMinutes(60);

            await _userManager.UpdateAsync(user);

            _logger.LogInformation("Refresh token renewed for {UserName}", username);

            return Ok(new
            {
                Token = newAccessToken,
                RefreshToken = newRefreshToken,
                Expiration = expiration
            });
        }




        /// <summary>
        /// Revokes the refresh token of a specific user.
        /// </summary>
        /// <param name="username">The username whose refresh token will be revoked.</param>
        /// <returns>
        /// No content if the token is successfully revoked.
        /// </returns>
        /// <response code="204">Token revoked successfully.</response>
        /// <response code="404">User not found.</response>

        [EnableRateLimiting("PerUser")]
        [Authorize(Policy = "AuthRevoke")]
        [HttpPost("revoke/{username}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Revoke(string username) {
            var user = await _userManager.FindByNameAsync(username);
            if (user is null) {
                _logger.LogWarning("Attempt to revoke tokens for non-existent user {UserName}", username);
                return NotFound("Invalid UserName");
            }

            user.RefreshToken = null;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("Refresh token revoked for {UserName}", username);

            return NoContent();
        }




        /// <summary>
        /// Creates a new role in the system.
        /// </summary>
        /// <param name="roleName">Name of the role to be created.</param>
        /// <returns>
        /// Success message if the role is created.
        /// </returns>
        /// <response code="200">Role created successfully.</response>
        /// <response code="400">Role already exists.</response>
        /// <response code="500">Role creation failed.</response>
        [Authorize(Policy = "RolesCreate")]
        [EnableRateLimiting("PerUser")]
        [HttpPost("createRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateRole(string roleName) {
            if (await _roleManager.RoleExistsAsync(roleName)) {
                _logger.LogWarning("Attempt to create existing role {RoleName}", roleName);
                return BadRequest(new Response { Status = "Error", Message = "The role already exists" });
            }

            var roleResult = await _roleManager.CreateAsync(new IdentityRole(roleName));
            if (!roleResult.Succeeded) {
                _logger.LogError("Issue adding new role {RoleName}", roleName);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new Response { Status = "Error", Message = $"Issue adding the new {roleName} role" });
            }

            _logger.LogInformation("Role {RoleName} added", roleName);
            return Ok(new Response { Status = "Success", Message = $"Role {roleName} added successfully" });
        }




        /// <summary>
        /// Assigns a role to an existing user.
        /// </summary>
        /// <param name="userEmail">Email of the user.</param>
        /// <param name="roleName">Role to assign.</param>
        /// <returns>
        /// Success message if the role assignment succeeds.
        /// </returns>
        /// <response code="200">Role assigned successfully.</response>
        /// <response code="404">User or role not found.</response>
        /// <response code="500">Role assignment failed.</response>
        [Authorize(Policy = "RolesAssign")]
        [EnableRateLimiting("PerUser")]
        [HttpPost("addUserToRole")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddUserToRole(string userEmail, string roleName) {
            var user = await _userManager.FindByEmailAsync(userEmail);
            if (user is null || !await _roleManager.RoleExistsAsync(roleName)) {
                _logger.LogWarning("Attempt to add role {RoleName} to non-existent user {UserEmail}", roleName, userEmail);
                return NotFound(new Response { Status = "Error", Message = "The user or role does not exist" });
            }

            var result = await _userManager.AddToRoleAsync(user, roleName);
            if (!result.Succeeded) {
                _logger.LogError("Failed to add role {RoleName} to user {UserEmail}", roleName, userEmail);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new Response { Status = "Error", Message = $"Failed to add the role {roleName} to the user" });
            }

            _logger.LogInformation("Role {RoleName} added to User {UserEmail}", roleName, userEmail);
            return Ok(new Response { Status = "Success", Message = $"The user has been assigned the role {roleName}" });
        }
    }
}
