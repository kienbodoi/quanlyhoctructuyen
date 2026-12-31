using Model;

namespace BLL.Interfaces;

public interface IUserBusiness
{
    bool Register(RegisterRequest req);
    string? Login(LoginRequest req);
    PagedResult Search(string? keyword, int page, int size);
    void SetRole(int id, string role);
    void SetLocked(int id, bool locked);
}