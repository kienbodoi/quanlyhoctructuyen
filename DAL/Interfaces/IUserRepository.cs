using Model;

namespace DAL.Interfaces;

public interface IUserRepository
{
    User? GetByEmail(string email);
    void Create(string fullName, string email, string hash);
    PagedResult Search(string keyword, int page, int size);
    void SetRole(int id, string role);
    void SetLocked(int id, bool locked);
}