using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DAL;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Model;

namespace BLL;

public class AuthBLL
{
    private readonly UserDAL _users;
    private readonly IConfiguration _config;
    public AuthBLL(UserDAL users, IConfiguration config) { _users = users; _config = config; }

    public bool Register(RegisterRequest req)
    {
        if (_users.GetByEmail(req.Email) != null) return false;
        _users.Create(req.FullName, req.Email, BCrypt.Net.BCrypt.HashPassword(req.Password));
        return true;
    }

    public string? Login(LoginRequest req)
    {
        var u = _users.GetByEmail(req.Email);
        if (u == null || u.IsLocked || !BCrypt.Net.BCrypt.Verify(req.Password, u.PasswordHash))
            return null;

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new Claim(ClaimTypes.Name, u.FullName),
            new Claim(ClaimTypes.Role, u.Role)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}