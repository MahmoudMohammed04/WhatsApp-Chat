using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MVC_Project2.Context;
using MVC_Project2.Models.JobModels;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MVC_Project2.Managers.Login_Register
{
    public class AuthManager
    {
        private readonly ContextApp _context;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IConfiguration _config;
        public AuthManager(
            ContextApp context,
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IConfiguration config)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _config = config;
        }


        public async Task<IManagerResult<Tokens>?> Login(string email, string password, bool rememberMe = false)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                return new ManagerResult<Tokens>("Email not found",ErrorType.NotFound);

            var result = await _signInManager.PasswordSignInAsync(user,password,rememberMe, false);

            if (result.Succeeded)
            {
                var jwt = await GenerateJwtToken(user);
                var refreshToken =  GenerateRefreshToken();

                var refreshTokenEntity = new RefreshToken
                {

                    Token = refreshToken,
                    UserId = user.Id,
                    ExpiresAt = DateTime.UtcNow.AddDays(7)

                };

                _context.RefreshTokens.Add(refreshTokenEntity);
                await _context.SaveChangesAsync();
                return new ManagerResult<Tokens> (new Tokens { Token = jwt, RefreshToken = refreshToken });
            }
            return new ManagerResult<Tokens> ("Password is incorrect",ErrorType.BadRequest);
        }

        public async Task<IManagerResult<Tokens>?> Register(string username, string email, string password,string role)
        {
            if (await _userManager.FindByEmailAsync(email) != null)
                return new ManagerResult<Tokens> ("Email already in use." , ErrorType.BadRequest);

            if (await _userManager.FindByNameAsync(username) != null)
                return new ManagerResult<Tokens> ("Username already in use." , ErrorType.BadRequest);

            var user = new User
            {
                UserName = username,
                Email = email,
                AvatarImage = "avatars/default.png"
            };

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                return new ManagerResult<Tokens> (errors , ErrorType.BadRequest);
            }

            var IsRoleExists = await _context.Roles.FirstOrDefaultAsync(x => x.Name == role);

            if (IsRoleExists == null)
            {
                return new ManagerResult<Tokens> ("Role not found", ErrorType.BadRequest);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, role);

            if (!roleResult.Succeeded)
            {
                var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                return new ManagerResult<Tokens> (errors, ErrorType.BadRequest);
            }

         

            var jwt = await GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken();

            var refreshTokenEntity = new RefreshToken
            {
                Token = refreshToken,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };

            _context.RefreshTokens.Add(refreshTokenEntity);
            await _context.SaveChangesAsync();

            await _signInManager.SignInAsync(user, false);

            return new ManagerResult<Tokens> (new Tokens { Token = jwt, RefreshToken = refreshToken });
        }

        public async Task Logout(string refreshToken)
        {
            var token = await _context.RefreshTokens
                .FirstOrDefaultAsync(x => x.Token == refreshToken);

            if (token != null)
            {
                token.IsRevoked = true;
                await _context.SaveChangesAsync();
            }

            await _signInManager.SignOutAsync();
        }

        public async Task<IManagerResult<Tokens>> Refresh(string refreshToken)
        {
            var token = await _context.RefreshTokens
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Token == refreshToken);

            if (token == null || token.IsRevoked || token.ExpiresAt < DateTime.UtcNow)
                return new ManagerResult<Tokens> ("Invalid refresh token", ErrorType.BadRequest);


            var newJwt = await GenerateJwtToken(token.User);
            var newRefreshToken = GenerateRefreshToken();
           
            token.IsRevoked = true;
            token.RevokedAt = DateTime.UtcNow;
            token.ReplacedByToken = newRefreshToken;

            var newRefreshEntity = new RefreshToken
            {
                Token = newRefreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                UserId = token.UserId
            };

            _context.RefreshTokens.Add(newRefreshEntity);
            await _context.SaveChangesAsync();

            return new ManagerResult<Tokens>(new Tokens { Token = newJwt, RefreshToken = newRefreshToken });
            
        }

        public async Task<IManagerResult<Tokens>?> ChangePassword(string email, string oldPassword, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return new ManagerResult<Tokens> ("User not found", ErrorType.NotFound);

            var result = await _userManager.ChangePasswordAsync(user, oldPassword, newPassword);

            if (result.Succeeded)
            {
                return new ManagerResult<Tokens> (new Tokens { Token = await GenerateJwtToken(user), RefreshToken = GenerateRefreshToken() });
            }

            return new ManagerResult<Tokens> ("Password is incorrect", ErrorType.BadRequest);
        }

        private string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }
        private async Task<string> GenerateJwtToken(User user)
        {
            var jwtSettings = _config.GetSection("JWT");


            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())

            };

            var roles = await _userManager.GetRolesAsync(user) ?? new List<string>();
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["DurationInMinutes"])
                ),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

   

    public class Tokens
    {
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
    }
}
