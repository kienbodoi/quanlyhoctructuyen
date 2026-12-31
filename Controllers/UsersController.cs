using BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace quanlyhoctructuyen.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "QuanTri")]
public class UsersController : ControllerBase
{
    private readonly IUserBusiness _users;
    public UsersController(IUserBusiness users) => _users = users;

    [HttpGet]
    public IActionResult Search(string? keyword, int page = 1, int size = 10) =>
        Ok(_users.Search(keyword, page, size));

    [HttpPut("{id}/role")]
    public IActionResult SetRole(int id, SetRoleRequest req)
    {
        _users.SetRole(id, req.Role);
        return NoContent();
    }

    [HttpPut("{id}/lock")]
    public IActionResult SetLocked(int id, SetLockRequest req)
    {
        _users.SetLocked(id, req.IsLocked);
        return NoContent();
    }
}