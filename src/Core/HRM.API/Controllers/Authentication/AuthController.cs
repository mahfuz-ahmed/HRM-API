using HRM.Application;
using HRM.Application.IRepository.Authentication;
using HRM.Contracts.Authentication.Request;
using HRM.Domain.Models.Entity.EmployeeModule;
using HRM.Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HRM.API.Controllers.Authentication
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IJwtTokenService _tokenService;
        private readonly ISender _sender;
        private readonly IPasswordHasher<Users> _passwordHasher;

        public AuthController(AppDbContext context, IJwtTokenService tokenService, ISender sender,IPasswordHasher<Users> passwordHasher)
        {
            _context = context;
            _tokenService = tokenService;
            _sender = sender;
            _passwordHasher = passwordHasher;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequests request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _sender.Send(new SignInQuery(request.Email,request.Password));

            if (result == null)
                return Unauthorized(new { message = "Invalid email or password" });

            return Ok(new
            {
                message = "Login successful",
                data = result
            });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request)
        {
            var principal = _tokenService.GetPrincipalFromExpiredToken(request.Token);
            if (principal == null) return BadRequest("Invalid token");

            var UserId = int.Parse(principal.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var storedToken = await _context.RefreshToken.FirstOrDefaultAsync(rt => rt.Token == request.RefreshToken && rt.UserId == UserId);

            if (storedToken == null || storedToken.IsRevoked || storedToken.IsUsed || storedToken.Expires < DateTime.UtcNow)
                return Unauthorized("Invalid refresh token");

            storedToken.IsUsed = true;
            _context.RefreshToken.Update(storedToken);

            var user = await _context.Users.FindAsync(UserId);
            var newJwt = _tokenService.GenerateAccessToken(user);
            var newRefreshToken = _tokenService.GenerateRefreshToken(user.Id, newJwt);

            _context.RefreshToken.Add(newRefreshToken);
            await _context.SaveChangesAsync();

            return Ok(new { token = newJwt, refreshToken = newRefreshToken.Token });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] string refreshToken)
        {
            var token = await _context.RefreshToken.FirstOrDefaultAsync(x => x.Token == refreshToken);
            if (token == null) return NotFound();

            token.IsRevoked = true;
            _context.RefreshToken.Update(token);
            await _context.SaveChangesAsync();
            return Ok();
        }


        [AllowAnonymous]
        [HttpPost("signup")]
        public async Task<IActionResult> AddEmployeeAsync([FromBody] CommandCompanyDto companyDto)
        {
            var result = await _sender.Send(new SignUpCommand(companyDto));
            return Ok(result);
        }
    }
}

