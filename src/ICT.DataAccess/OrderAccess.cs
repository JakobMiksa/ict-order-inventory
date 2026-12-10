using System.Transactions;
using ICT.Model;
using Microsoft.Data.SqlClient;

namespace ICT.DataAccess;

public class OrderAccess
{
    private readonly string _connectionString;

    public OrderAccess(string connectionString)
    {
        _connectionString = connectionString;
    }

    public int Create(Order order)
    {
        int orderId;

        TransactionOptions options = new TransactionOptions();
        options.IsolationLevel = IsolationLevel.ReadUncommitted;

        using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, options))
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    using (SqlCommand insertOrder = connection.CreateCommand())
                    {
                        insertOrder.CommandText = "INSERT INTO Orders (MemberId, OrderRoundId, OrderDate, Status) OUTPUT INSERTED.Id VALUES (@memberId, @orderRoundId, @orderDate, 'Bestilt')";
                        insertOrder.Parameters.AddWithValue("memberId", order.MemberId);
                        insertOrder.Parameters.AddWithValue("orderRoundId", order.OrderRoundId);
                        insertOrder.Parameters.AddWithValue("orderDate", order.OrderDate);
                        orderId = (int)insertOrder.ExecuteScalar();
                    }

                    foreach (OrderLine line in order.Lines)
                    {
                        using (SqlCommand insertLine = connection.CreateCommand())
                        {
                            insertLine.CommandText = "INSERT INTO OrderLine (OrderId, ProductId, Quantity, UnitPrice) SELECT @orderId, Id, @quantity, Price FROM Product WHERE Id = @productId";
                            insertLine.Parameters.AddWithValue("orderId", orderId);
                            insertLine.Parameters.AddWithValue("productId", line.ProductId);
                            insertLine.Parameters.AddWithValue("quantity", line.Quantity);
                            if (insertLine.ExecuteNonQuery() == 0)
                            {
                                throw new InvalidOperationException("En af varerne findes ikke.");
                            }
                        }

                        using (SqlCommand updateStock = connection.CreateCommand())
                        {
                            updateStock.CommandText = "UPDATE Product SET StockQuantity = StockQuantity - @quantity WHERE Id = @productId AND StockQuantity >= @quantity";
                            updateStock.Parameters.AddWithValue("productId", line.ProductId);
                            updateStock.Parameters.AddWithValue("quantity", line.Quantity);
                            if (updateStock.ExecuteNonQuery() == 0)
                            {
                                return 0;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 1205)
                {
                    return 0;
                }
                throw;
            }

            scope.Complete();
        }

        return orderId;
    }

    public bool Cancel(int orderId, int memberId, int orderRoundId)
    {
        TransactionOptions options = new TransactionOptions();
        options.IsolationLevel = IsolationLevel.ReadUncommitted;

        using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, options))
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand cancelOrder = connection.CreateCommand())
                {
                    cancelOrder.CommandText = "UPDATE Orders SET Status = 'Fortrudt' WHERE Id = @orderId AND MemberId = @memberId AND OrderRoundId = @orderRoundId AND Status = 'Bestilt'";
                    cancelOrder.Parameters.AddWithValue("orderId", orderId);
                    cancelOrder.Parameters.AddWithValue("memberId", memberId);
                    cancelOrder.Parameters.AddWithValue("orderRoundId", orderRoundId);
                    if (cancelOrder.ExecuteNonQuery() == 0)
                    {
                        return false;
                    }
                }

                using (SqlCommand returnStock = connection.CreateCommand())
                {
                    returnStock.CommandText = "UPDATE Product SET StockQuantity = Product.StockQuantity + l.Quantity FROM Product JOIN OrderLine l ON l.ProductId = Product.Id WHERE l.OrderId = @orderId";
                    returnStock.Parameters.AddWithValue("orderId", orderId);
                    returnStock.ExecuteNonQuery();
                }
            }

            scope.Complete();
        }

        return true;
    }

    public List<Order> GetByMember(int memberId)
    {
        List<Order> orders = new List<Order>();
        Order? order = null;

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            SqlCommand command = new SqlCommand(
                "SELECT o.Id, o.OrderDate, o.Status, p.Name, l.Quantity, l.UnitPrice " +
                "FROM Orders o JOIN OrderLine l ON l.OrderId = o.Id JOIN Product p ON p.Id = l.ProductId " +
                "WHERE o.MemberId = @memberId ORDER BY o.Id DESC", connection);
            command.Parameters.AddWithValue("memberId", memberId);

            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    int orderId = reader.GetInt32(reader.GetOrdinal("Id"));
                    if (order == null || order.Id != orderId)
                    {
                        order = new Order();
                        order.Id = orderId;
                        order.MemberId = memberId;
                        order.OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate"));
                        order.Status = reader.GetString(reader.GetOrdinal("Status"));
                        orders.Add(order);
                    }

                    OrderLine line = new OrderLine();
                    line.OrderId = orderId;
                    line.ProductName = reader.GetString(reader.GetOrdinal("Name"));
                    line.Quantity = reader.GetInt32(reader.GetOrdinal("Quantity"));
                    line.UnitPrice = reader.GetDecimal(reader.GetOrdinal("UnitPrice"));
                    order.Lines.Add(line);
                }
            }
        }

        return orders;
    }
}
