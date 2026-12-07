using ICT.Model;

namespace ICT.Tests;

public class OrderTests
{
    [Fact]
    public void Total_IsQuantityTimesUnitPriceForAllLines()
    {
        Order order = new Order();
        order.Lines.Add(new OrderLine { ProductName = "Ost", Quantity = 2, UnitPrice = 45.50m });
        order.Lines.Add(new OrderLine { ProductName = "Mælk", Quantity = 1, UnitPrice = 12.00m });

        Assert.Equal(103.00m, order.Total);
    }

    [Fact]
    public void Total_WithoutLines_IsZero()
    {
        Order order = new Order();

        Assert.Equal(0m, order.Total);
    }
}
