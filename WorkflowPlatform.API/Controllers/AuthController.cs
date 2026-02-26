using Microsoft.AspNetCore.Mvc;
using WorkflowPlatform.Application.DTOs;
using WorkflowPlatform.Application.Interfaces;
using WorkflowPlatform.Domain.Entities;
using WorkflowPlatform.Domain.Constants;

namespace WorkflowPlatform.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _hasher;
        private readonly ITokenService _tokenService;

        public AuthController(
            IUnitOfWork unitOfWork,
            IPasswordHasher hasher,
            ITokenService tokenService)
        {
            _unitOfWork = unitOfWork;
            _hasher = hasher;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var existingUser = await _unitOfWork.Users
                .GetByEmailAsync(request.Email);

            if (existingUser != null)
                return BadRequest("User already exists");

            var hash = _hasher.Hash(request.Password);

            var user = new User(
                request.Name,
                request.Email,
                hash,
                Roles.User
            );

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            return Ok("User registered");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _unitOfWork.Users
                .GetByEmailAsync(request.Email);

            if (user == null)
                return Unauthorized("Invalid credentials");

            var valid = _hasher.Verify(request.Password, user.PasswordHash);

            if (!valid)
                return Unauthorized("Invalid credentials");

            var token = _tokenService.GenerateToken(
                user.Id,
                user.Email,
                user.Role
            );

            return Ok(token);
        }
    }
}
