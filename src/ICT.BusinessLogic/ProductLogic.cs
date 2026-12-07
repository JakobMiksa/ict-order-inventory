using ICT.DataAccess;
using ICT.Model;

namespace ICT.BusinessLogic;

public class ProductLogic
{
    private readonly ProductAccess _productAccess;

    public ProductLogic(string connectionString)
    {
        _productAccess = new ProductAccess(connectionString);
    }

    public List<Product> GetAll()
    {
        return _productAccess.GetAll();
    }

    public void AddStock(int productId, int amount)
    {
        if (amount <= 0)
        {
            throw new InvalidOperationException("Antal skal være mindst 1.");
        }

        if (!_productAccess.AddStock(productId, amount))
        {
            throw new InvalidOperationException("Varen findes ikke.");
        }
    }

    public int Create(Product product)
    {
        Validate(product);
        product.StockQuantity = 0;
        product.Id = _productAccess.Create(product);
        return product.Id;
    }

    public void Update(Product product)
    {
        Validate(product);

        if (!_productAccess.Update(product))
        {
            throw new InvalidOperationException("Varen findes ikke.");
        }
    }

    private void Validate(Product product)
    {
        product.Name = product.Name.Trim();
        if (product.Name == "")
        {
            throw new InvalidOperationException("Skriv et navn.");
        }

        if (product.Price <= 0)
        {
            throw new InvalidOperationException("Prisen skal være over 0 kr.");
        }
    }
}
