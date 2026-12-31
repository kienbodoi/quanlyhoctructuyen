using System.Data;
using DAL.Helper;
using DAL.Interfaces;
using Model;

namespace DAL;

public class UserRepository : IUserRepository
{
    private readonly IDatabaseHelper _db;
    public UserRepository(IDatabaseHelper db) => _db = db;

    public User? GetByEmail(string email)
    {
        var t = _db.Query("sp_NguoiDung_LayTheoEmail", ("@Email", email));
        if (t.Rows.Count == 0) return null;
        var r = t.Rows[0];
        return new User
        {
            Id = (int)r["Ma"],
            FullName = (string)r["HoTen"],
            Email = (string)r["Email"],
            PasswordHash = (string)r["MatKhauMaHoa"],
            Role = (string)r["VaiTro"],
            IsLocked = (bool)r["BiKhoa"]
        };
    }

    public void Create(string fullName, string email, string hash) =>
        _db.Execute("sp_NguoiDung_Them", ("@HoTen", fullName), ("@Email", email), ("@MatKhau", hash));

    public PagedResult Search(string keyword, int page, int size)
    {
        var t = _db.Query("sp_NguoiDung_TimKiem", ("@TuKhoa", keyword), ("@Trang", page), ("@KichThuoc", size));
        var items = t.Rows.Cast<DataRow>().Select(r => new UserItem(
            (int)r["Ma"], (string)r["HoTen"], (string)r["Email"], (string)r["VaiTro"], (bool)r["BiKhoa"])).ToList();
        return new PagedResult(items, t.Rows.Count == 0 ? 0 : (int)t.Rows[0]["Tong"]);
    }

    public void SetRole(int id, string role) => _db.Execute("sp_NguoiDung_DoiVaiTro", ("@Ma", id), ("@VaiTro", role));
    public void SetLocked(int id, bool locked) => _db.Execute("sp_NguoiDung_Khoa", ("@Ma", id), ("@BiKhoa", locked));
}