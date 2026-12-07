using ICT.BusinessLogic;
using ICT.Model;

namespace ICT.Tests;

public class ProductLogicTests
{
    [Fact]
    public void AddStock_WithZero_IsRejected()
    {
        ProductLogic logic = new ProductLogic("Server=ikke-brugt");

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => logic.AddStock(1, 0));

        Assert.Equal("Antal skal være mindst 1.", ex.Message);
    }

    [Fact]
    public void AddStock_WithNegativeAmount_IsRejected()
    {
        ProductLogic logic = new ProductLogic("Server=ikke-brugt");

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => logic.AddStock(1, -5));

        Assert.Equal("Antal skal være mindst 1.", ex.Message);
    }

    [Fact]
    public void Create_WithEmptyName_IsRejected()
    {
        ProductLogic logic = new ProductLogic("Server=ikke-brugt");
        Product product = new Product { Name = "   ", Price = 20 };

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => logic.Create(product));

        Assert.Equal("Skriv et navn.", ex.Message);
    }

    [Fact]
    public void Create_WithPriceZero_IsRejected()
    {
        ProductLogic logic = new ProductLogic("Server=ikke-brugt");
        Product product = new Product { Name = "Kartofler", Price = 0 };

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => logic.Create(product));

        Assert.Equal("Prisen skal være over 0 kr.", ex.Message);
    }

    [Fact]
    public void Update_WithNegativePrice_IsRejected()
    {
        ProductLogic logic = new ProductLogic("Server=ikke-brugt");
        Product product = new Product { Id = 1, Name = "Ost", Price = -10 };

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => logic.Update(product));

        Assert.Equal("Prisen skal være over 0 kr.", ex.Message);
    }
}
