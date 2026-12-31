using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Model;

namespace DAL;

public class UserDAL
{
    private readonly string _cs;
    public UserDAL(IConfiguration config) => _cs = config.GetConnectionString("Default")!;

    public void Create(string fullName, string email, string hash)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand("sp_NguoiDung_Them", con) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@HoTen", fullName);
        cmd.Parameters.AddWithValue("@Email", email);
        cmd.Parameters.AddWithValue("@MatKhau", hash);
        con.Open();
        cmd.ExecuteNonQuery();
    }

    public User? GetByEmail(string email)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = new SqlCommand("sp_NguoiDung_LayTheoEmail", con) { CommandType = CommandType.StoredProcedure };
        cmd.Parameters.AddWithValue("@Email", email);
        con.Open();
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new User
        {
            Id = r.GetInt32(0),
            FullName = r.GetString(1),
            Email = r.GetString(2),
            PasswordHash = r.GetString(3),
            Role = r.GetString(4),
            IsLocked = r.GetBoolean(5)
        };
    }
}