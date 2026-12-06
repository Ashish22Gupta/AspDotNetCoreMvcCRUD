using System.Data;
using HotelManagement.Models;
using Microsoft.Data.SqlClient;

namespace HotelManagement.Data;

public class GuestRepository{
    private readonly string _connectionstring;
    public GuestRepository(IConfiguration config){
        _connectionstring = config.GetConnectionString("DefaultConnection")!;
    }

    public bool EmailExists(string email){
        const string sql = "Select Count(1) from Guests where Email = @Email";
        var conn = new SqlConnection(_connectionstring);
        var cmd = new SqlCommand(sql,conn);
        cmd.Parameters.Add("@Email",SqlDbType.NVarChar,150).Value=email;
        conn.Open();
        return (int)cmd.ExecuteScalar() > 0;
    }

    public void Add(Guest guest){
        const string sql = @"Insert Into Guests(Name, Email, DOB) Values(@Name,@Email,@DOB)";
        var conn = new SqlConnection(_connectionstring);
        var cmd = new SqlCommand(sql,conn);
        cmd.Parameters.Add("@Name",SqlDbType.NVarChar,100).Value=guest.Name;
        cmd.Parameters.Add("@Email",SqlDbType.NVarChar,100).Value=guest.Email;
        cmd.Parameters.Add("@DOB",SqlDbType.Date).Value=guest.DOB;
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public List<Guest> GetAll(){
        var guests = new List<Guest>();
        const string sql = "Select Id, Name, Email, DOB from Guests Order by Id Desc";
        using var conn = new SqlConnection(_connectionstring);
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while(reader.Read()){
            guests.Add(new Guest{
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                DOB = reader.GetDateTime(reader.GetOrdinal("DOB")),
            });
        }
        return guests;
    }
}