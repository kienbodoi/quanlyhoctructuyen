using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BLL.Interfaces;
using DAL.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Model;

namespace BLL;

public class UserBusiness : IUserBusiness
{
    private readonly IUserRepository _repo;
    private readonly IConfiguration _config;
    public UserBusiness(IUserRepository repo, IConfiguration config) { _repo = repo; _config = config; }

    public bool Register(RegisterRequest req)
    {
        if (_repo.GetByEmail(req.Email) != null) return false;
        _repo.Create(req.FullName, req.Email, BCrypt.Net.BCrypt.HashPassword(req.Password));
        return true;
    }

    public string? Login(LoginRequest req)
    {
        var u = _repo.GetByEmail(req.Email);
        if (u == null || u.IsLocked || !BCrypt.Net.BCrypt.Verify(req.Password, u.PasswordHash)) return null;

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

    public PagedResult Search(string? keyword, int page, int size) =>
        _repo.Search(keyword ?? "", Math.Max(page, 1), Math.Clamp(size, 1, 100));
    public void SetRole(int id, string role) => _repo.SetRole(id, role);
    public void SetLocked(int id, bool locked) => _repo.SetLocked(id, locked);
}