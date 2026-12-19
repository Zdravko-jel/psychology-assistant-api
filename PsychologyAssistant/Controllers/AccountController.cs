using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PsychologyAssistant.DTOs.Account;
using PsychologyAssistant.Interfaces;
using PsychologyAssistant.Models;
using System.Security.Claims;

namespace PsychologyAssistant.Controllers
{
    [Route("api/account")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly ITokenService _tokenService;
        private readonly SignInManager<User> _signInManager;

        public AccountController(UserManager<User> userManager, ITokenService tokenService, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _signInManager = signInManager;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerUserDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var user = new User
                {
                    UserName = registerUserDto.Username,
                    Email = registerUserDto.Email,
                    FirstName = registerUserDto.FirstName,
                    LastName = registerUserDto.LastName,
                    BirthDate = registerUserDto.BirthDate,
                    Specialization = registerUserDto.Specialization,
                    PhoneNumber = registerUserDto.PhoneNumber,
                    Gender = registerUserDto.Gender,
                    LicenceNumber = registerUserDto.LicenceNumber,
                    WorkingHoursStart = registerUserDto.WorkingHoursStart,
                    WorkingHoursEnd = registerUserDto.WorkingHoursEnd,
                    OfficeAddress = registerUserDto.OfficeAddress,
                };

                var createdUser = await _userManager.CreateAsync(user, registerUserDto.Password);

                if (createdUser.Succeeded)
                {
                    var roleResult = await _userManager.AddToRoleAsync(user, "User");
                    if (roleResult.Succeeded)
                    {
                        return Ok(
                            new NewUserDto
                            {
                                Username = user.UserName,
                                Email = user.Email,
                                Token = _tokenService.CreateToken(user)
                            }
                        );
                    }
                    else
                    {
                        return BadRequest(roleResult.Errors);
                    }
                }
                else
                {
                    return BadRequest(createdUser.Errors);
                }
            }
            catch (Exception e)
            {
                return StatusCode(500, $"Internal server error: {e.Message}");
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginUserDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                var user = await _userManager.Users.FirstOrDefaultAsync(x => x.UserName == loginUserDto.Username);
                if (user == null)
                {
                    return Unauthorized("Invalid username.");
                }

                var result = await _signInManager.CheckPasswordSignInAsync(user, loginUserDto.Password, false);
                if (!result.Succeeded)
                {
                    return Unauthorized("Username not found and/or passoword incorrect.");
                }

                return Ok(
                    new NewUserDto
                    {
                        Username = user.UserName,
                        Email = user.Email,
                        Token = _tokenService.CreateToken(user)
                    }
                );
            }
            catch (Exception e)
            {
                return StatusCode(500, $"Internal server error: {e.Message}");
            }
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = GetUserId();

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            var profile = new ProfileDto
            {
                Username = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                BirthDate = user.BirthDate,
                Specialization = user.Specialization,
                Gender = user.Gender,
                PhoneNumber = user.PhoneNumber,
                LicenceNumber = user.LicenceNumber,
                OfficeAddress = user.OfficeAddress,
                WorkingHoursStart = user.WorkingHoursStart,
                WorkingHoursEnd = user.WorkingHoursEnd
            };

            return Ok(profile);
        }

        [Authorize]
        [HttpPut("me")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateProfileDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            var existingEmail = await _userManager.FindByEmailAsync(dto.Email!);

            if (existingEmail != null && existingEmail.Id != userId)
                return BadRequest("Този имейл вече се използва.");

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Email = dto.Email;
            user.NormalizedEmail = _userManager.NormalizeEmail(dto.Email);
            user.BirthDate = dto.BirthDate;
            user.Specialization = dto.Specialization;
            user.Gender = dto.Gender;
            user.PhoneNumber = dto.PhoneNumber;
            user.LicenceNumber = dto.LicenceNumber;
            user.OfficeAddress = dto.OfficeAddress;
            user.WorkingHoursStart = dto.WorkingHoursStart;
            user.WorkingHoursEnd = dto.WorkingHoursEnd;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new ProfileDto
            {
                Username = user.UserName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                BirthDate = user.BirthDate,
                Specialization = user.Specialization,
                Gender = user.Gender,
                PhoneNumber = user.PhoneNumber,
                LicenceNumber = user.LicenceNumber,
                OfficeAddress = user.OfficeAddress,
                WorkingHoursStart = user.WorkingHoursStart,
                WorkingHoursEnd = user.WorkingHoursEnd
            });
        }
    }
}
