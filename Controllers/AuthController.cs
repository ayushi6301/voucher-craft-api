using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using VoucherAPI.DTOs;
using VoucherAPI.Models;

namespace VoucherAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;

           public AuthController(UserManager<AppUser> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }
      

      //POST: api/auth/register
      [HttpPost("register")]

        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            if(!ModelState.IsValid)
            return BadRequest(ModelState);

            // Check if user already exists
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if(existingUser != null)
            return BadRequest("User already exist with this email");

            //create new user
            var User = new AppUser
            {
                FullName = dto.FullName,
                Email = dto.Email,
                UserName = dto.Email
            };

            //save User to database
            var result = await _userManager.CreateAsync(User, dto.Password);

            if(!result.Succeeded)
            return BadRequest(result.Errors);

            return Ok("User registered successfully!");
            
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult>Login(LoginDTO dto)
        {
            //check validation
            if(!ModelState.IsValid)
            return BadRequest(ModelState);

            //check if user exist
            var User = await _userManager.FindByEmailAsync(dto.Email);
            if(User == null)
            return Unauthorized("Invalid email or password");

            //check password
            var isPasswordValid = await _userManager.CheckPasswordAsync(User, dto.Password);
            if(!isPasswordValid)
            return Unauthorized("Invalid email or password");

            //Generate JWT token
            var token = GenerateJwtToken(User);

            return Ok(new AuthResponseDTO
            {
                Token = token,
                Email = User.Email!,
                FullName = User.FullName
            });
        }
        private string GenerateJwtToken(AppUser User)
        {
            //claims are the user information packed inside the token
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, User.Id),
                new Claim(ClaimTypes.Email, User.Email!),
                new Claim(ClaimTypes.Name, User.FullName)
            };

            //Reads "ThisIsMySecretKeyForJWTToken12345" from appsettings.json
            //Converts it to bytes (computer readable format). secret key = token password

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

           //Combines key + algorithm together
           //HmacSha256 is the encryption algorithm used to sign
           //Like a wax seal on an envelope 🔏

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],       //who created token
                audience: _configuration["Jwt:Audience"],   //who can use token
                claims: claims,                             //user data
                expires: DateTime.Now.AddHours(24),         // token expires in 24 hours
                signingCredentials: credentials             //signature-proves token is genuine
            );

             //convert token object to string look like-feyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        
    }

}