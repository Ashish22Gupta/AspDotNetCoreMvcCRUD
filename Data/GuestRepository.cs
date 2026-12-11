using System.Data;
using AspDotNetCoreMvcCRUD.Models;
using Microsoft.Data.SqlClient;
namespace AspDotNetCoreMvcCRUD.Data;
public class GuestRepository{
    private readonly string _connectionString;
    public GuestRepository(IConfiguration Config){
        _connectionString = Config.GetConnectionString("DefaultConnection")!;
    }
    public bool EmailExists(string email){
        const string sql = "Select Count(1) from Guests where Email=@Email";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql,conn);
        cmd.Parameters.Add("@Email",SqlDbType.NVarChar,150).Value=email;
        conn.Open();
        return (int)cmd.ExecuteScalar() > 0;
    }
    public void Add(Guest guest){
        const string sql = @"Insert Into Guests(Name, Email, DOB) Values(@Name,@Email, @DOB)";
        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql,conn);
        cmd.Parameters.Add("@Name",SqlDbType.NVarChar,100).Value=guest.Name;
        cmd.Parameters.Add("@Email",SqlDbType.NVarChar,150).Value=guest.Email;
        cmd.Parameters.Add("@DOB",SqlDbType.Date).Value=guest.DOB;
        conn.Open();
        cmd.ExecuteNonQuery();
    }
}