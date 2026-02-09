using ApiAlunos.Application.DTOs.Auth;
using ApiAlunos.Application.Services.Auth;
using ApiAlunos.Authorization;
using ApiAlunos.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ApiAlunos.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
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



        [EnableRateLimiting("PerUser")]
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel loginModel) {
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



        [EnableRateLimiting("PerUser")]
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel registerModel) {
            var userExists = await _userManager.FindByNameAsync(registerModel.UserName!);
            if (userExists != null) {
                _logger.LogWarning("Attempt to register already existing user {UserName}", registerModel.UserName);
                return StatusCode(StatusCodes.Status500InternalServerError,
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



        [EnableRateLimiting("PerUser")]
        [AllowAnonymous]
        [HttpPost("refresh-token")]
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



        [Authorize(Policy = "AuthRevoke")]
        [HttpPost("revoke/{username}")]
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


        [Authorize(Policy = "RolesCreate")]
        [HttpPost("createRole")]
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


        [Authorize(Policy = "RolesAssign")]
        [HttpPost("addUserToRole")]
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
