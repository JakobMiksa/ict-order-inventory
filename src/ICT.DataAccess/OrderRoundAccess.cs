using ICT.Model;
using Microsoft.Data.SqlClient;

namespace ICT.DataAccess;

public class OrderRoundAccess
{
    private readonly string _connectionString;

    public OrderRoundAccess(string connectionString)
    {
        _connectionString = connectionString;
    }

    public OrderRound? GetOpen()
    {
        OrderRound? round = null;

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            SqlCommand command = new SqlCommand("SELECT Id, Start, Deadline FROM OrderRound WHERE Start <= @now AND Deadline > @now", connection);
            command.Parameters.AddWithValue("now", DateTime.Now);

            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    round = new OrderRound();
                    round.Id = reader.GetInt32(reader.GetOrdinal("Id"));
                    round.Start = reader.GetDateTime(reader.GetOrdinal("Start"));
                    round.Deadline = reader.GetDateTime(reader.GetOrdinal("Deadline"));
                }
            }
        }

        return round;
    }

    public List<OrderRound> GetAll()
    {
        List<OrderRound> rounds = new List<OrderRound>();

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            SqlCommand command = new SqlCommand("SELECT Id, Start, Deadline FROM OrderRound ORDER BY Start DESC", connection);

            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    OrderRound round = new OrderRound();
                    round.Id = reader.GetInt32(reader.GetOrdinal("Id"));
                    round.Start = reader.GetDateTime(reader.GetOrdinal("Start"));
                    round.Deadline = reader.GetDateTime(reader.GetOrdinal("Deadline"));
                    rounds.Add(round);
                }
            }
        }

        return rounds;
    }

    public bool Overlaps(DateTime start, DateTime deadline)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM OrderRound WHERE Start < @deadline AND Deadline > @start", connection);
            command.Parameters.AddWithValue("start", start);
            command.Parameters.AddWithValue("deadline", deadline);
            return (int)command.ExecuteScalar() > 0;
        }
    }

    public int Create(OrderRound round)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            SqlCommand command = new SqlCommand("INSERT INTO OrderRound (Start, Deadline) OUTPUT INSERTED.Id VALUES (@start, @deadline)", connection);
            command.Parameters.AddWithValue("start", round.Start);
            command.Parameters.AddWithValue("deadline", round.Deadline);
            return (int)command.ExecuteScalar();
        }
    }

    public bool Close(int roundId)
    {
        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            SqlCommand command = new SqlCommand("UPDATE OrderRound SET Deadline = @now WHERE Id = @id AND Start <= @now AND Deadline > @now", connection);
            command.Parameters.AddWithValue("id", roundId);
            command.Parameters.AddWithValue("now", DateTime.Now);
            return command.ExecuteNonQuery() > 0;
        }
    }
}
