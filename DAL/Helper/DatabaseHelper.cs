using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace DAL.Helper;

public interface IDatabaseHelper
{
    DataTable Query(string proc, params (string Name, object Value)[] args);
    void Execute(string proc, params (string Name, object Value)[] args);
}

public class DatabaseHelper : IDatabaseHelper
{
    private readonly string _cs;
    public DatabaseHelper(IConfiguration config) => _cs = config.GetConnectionString("Default")!;

    public DataTable Query(string proc, params (string Name, object Value)[] args)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = Create(con, proc, args);
        var table = new DataTable();
        using var adapter = new SqlDataAdapter(cmd);
        adapter.Fill(table);
        return table;
    }

    public void Execute(string proc, params (string Name, object Value)[] args)
    {
        using var con = new SqlConnection(_cs);
        using var cmd = Create(con, proc, args);
        con.Open();
        cmd.ExecuteNonQuery();
    }

    private static SqlCommand Create(SqlConnection con, string proc, (string Name, object Value)[] args)
    {
        var cmd = new SqlCommand(proc, con) { CommandType = CommandType.StoredProcedure };
        foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value);
        return cmd;
    }
}