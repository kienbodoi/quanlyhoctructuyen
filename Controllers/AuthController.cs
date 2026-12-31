using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace quanlyhoctructuyen.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserBusiness _auth;
    public AuthController(IUserBusiness auth) => _auth = auth;

    [HttpPost("register")]
    public IActionResult Register(RegisterRequest req) =>
        _auth.Register(req) ? Ok(new { message = "Đăng ký thành công" })
                            : Conflict(new { message = "Email đã tồn tại" });

    [HttpPost("login")]
    public IActionResult Login(LoginRequest req)
    {
        var token = _auth.Login(req);
        return token == null ? Unauthorized(new { message = "Sai thông tin hoặc tài khoản bị khóa" })
                             : Ok(new { token });
    }
}