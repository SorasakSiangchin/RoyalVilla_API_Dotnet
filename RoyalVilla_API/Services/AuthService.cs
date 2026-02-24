using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RoyalVilla_API.Data;
using RoyalVilla.DTO;
using RoyalVilla_API.Models;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace RoyalVilla_API.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;

        public AuthService(ApplicationDbContext db , IMapper mapper , IConfiguration configuration)
        {
            _db  = db;
            _mapper = mapper;
            _configuration = configuration;
        }
        public async Task<bool> IsEmailExistsAsync(string email)
        {
            // CurrentCultureIgnoreCase = เปรียบเทียบ string โดยไม่สนใจตัวพิมพ์เล็ก/ใหญ่ ตามวัฒนธรรมของระบบ
            return await _db.Users.AnyAsync(u => u.Email.ToLower().Trim() == email.ToLower().Trim());
        }

        public async Task<LoginReponseDTO?> LoginAsync(LoginRequestDTO loginRequestDTO)
        {
            try
            {
                var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == loginRequestDTO.Email.ToLower());
           
            if(user == null || user.Password != loginRequestDTO.Password)
            {
                return null;
            }

            // generate TOKEN

            var token = GenerateJwtToken(user);

                return new LoginReponseDTO
            {
                UserDTO = _mapper.Map<UserDTO>(user) ,
                Token = token
                };

            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"An unexpected error occurred during user login", ex
                    );
            }
        }

        public async Task<UserDTO?> RegisterAsync(RegisterationRequestDTO registerationRequestDTO)
        {
            try
            {
                if (await IsEmailExistsAsync(registerationRequestDTO.Email))
                {
                    // InvalidOperationException = Exception ที่ใช้เมื่อ Operation(การทำงาน) ไม่ถูกต้อง หรือสถานะไม่เหมาะสม
                    throw new InvalidOperationException(
                        $"User with Email '{registerationRequestDTO.Email}' already exists.");
                }

                User user = new()
                {
                    Email = registerationRequestDTO.Email,
                    Name = registerationRequestDTO.Name,
                    Password = registerationRequestDTO.Password,
                    Role = string.IsNullOrEmpty(registerationRequestDTO.Role) ? "Customer" : registerationRequestDTO.Role,
                    CreatedDate = DateTime.Now
                };

                await _db.Users.AddAsync(user);
                await _db.SaveChangesAsync();

                return _mapper.Map<UserDTO>(user);
            }
            catch (Exception ex)
            {
               throw new InvalidOperationException(
                   $"An unexpected error occurred during user registration" , ex
                   );
            }
        }

        private string GenerateJwtToken(User user)
        {
            var key = Encoding.ASCII.GetBytes(_configuration.GetSection("JwtSettings")["Secret"]);

            //  SecurityTokenDescriptor เป็น "แบบแผน" ที่บอก JWT Handler ว่า "สร้าง token ตามข้อมูลนี้"
            var tokenDescriptor = new SecurityTokenDescriptor {

                // ข้อมูลที่เก็บใน token (ใคร ชื่ออะไร อีเมล อะไร)
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier , user.Id.ToString()) ,
                    new Claim(ClaimTypes.Name , user.Name) ,
                    new Claim(ClaimTypes.Email , user.Email) ,
                    new Claim(ClaimTypes.Role , user.Role)
                }) ,
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),  // ① Secret Key (รหัสลับ)
                    SecurityAlgorithms.HmacSha256Signature // ② วิธีการเซ็นชื่อหรือ Algorithm สำหรับสร้าง Signature (ลายเซ็น) ของ Token
                    )
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
