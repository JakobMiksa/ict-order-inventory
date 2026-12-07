using ICT.Model;
using Microsoft.Data.SqlClient;

namespace ICT.DataAccess;

public class MemberAccess
{
    private readonly string _connectionString;

    public MemberAccess(string connectionString)
    {
        _connectionString = connectionString;
    }

    public Member? GetByEmail(string email)
    {
        Member? member = null;

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            SqlCommand command = new SqlCommand("SELECT Id, Name, Email, PasswordHash, PasswordSalt, IsAdmin FROM Member WHERE Email = @email", connection);
            command.Parameters.AddWithValue("email", email);

            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    member = new Member();
                    member.Id = reader.GetInt32(reader.GetOrdinal("Id"));
                    member.Name = reader.GetString(reader.GetOrdinal("Name"));
                    member.Email = reader.GetString(reader.GetOrdinal("Email"));
                    member.PasswordHash = (byte[])reader["PasswordHash"];
                    member.PasswordSalt = (byte[])reader["PasswordSalt"];
                    member.IsAdmin = reader.GetBoolean(reader.GetOrdinal("IsAdmin"));
                }
            }
        }

        return member;
    }
}
