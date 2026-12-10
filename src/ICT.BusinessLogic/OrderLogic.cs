using ICT.DataAccess;
using ICT.Model;

namespace ICT.BusinessLogic;

public class OrderLogic
{
    private readonly OrderAccess _orderAccess;
    private readonly OrderRoundAccess _orderRoundAccess;
    private readonly ProductAccess _productAccess;
    private readonly Random _random = new Random();

    public OrderLogic(string connectionString)
    {
        _orderAccess = new OrderAccess(connectionString);
        _orderRoundAccess = new OrderRoundAccess(connectionString);
        _productAccess = new ProductAccess(connectionString);
    }

    public int PlaceOrder(Order order)
    {
        order.Lines = order.Lines.Where(line => line.Quantity > 0).ToList();
        if (order.Lines.Count == 0)
        {
            throw new InvalidOperationException("Vælg mindst én vare.");
        }

        OrderRound? openRound = _orderRoundAccess.GetOpen();
        if (openRound == null)
        {
            throw new InvalidOperationException("Runden er lukket, så du kan ikke bestille lige nu.");
        }

        order.OrderRoundId = openRound.Id;

        for (int attempt = 1; attempt <= 10; attempt++)
        {
            foreach (OrderLine line in order.Lines)
            {
                int? stock = _productAccess.GetStockQuantity(line.ProductId);
                if (stock == null)
                {
                    throw new InvalidOperationException("En af varerne findes ikke.");
                }

                if (stock < line.Quantity)
                {
                    throw new InvalidOperationException("Desværre, en af varerne er udsolgt, så bestillingen blev ikke gennemført.");
                }
            }

            order.OrderDate = DateTime.Now;
            int orderId = _orderAccess.Create(order);
            if (orderId > 0)
            {
                order.Id = orderId;
                return orderId;
            }

            Thread.Sleep(_random.Next(1, 50));
        }

        throw new InvalidOperationException("Der er mange bestillinger lige nu. Prøv igen om lidt.");
    }

    public void Cancel(int orderId, int memberId)
    {
        OrderRound? openRound = _orderRoundAccess.GetOpen();
        if (openRound == null)
        {
            throw new InvalidOperationException("Runden er lukket, så bestillingen kan ikke fortrydes.");
        }

        if (!_orderAccess.Cancel(orderId, memberId, openRound.Id))
        {
            throw new InvalidOperationException("Bestillingen kan ikke fortrydes. Den er allerede fortrudt, eller runden er lukket.");
        }
    }

    public List<Order> GetForMember(int memberId)
    {
        return _orderAccess.GetByMember(memberId);
    }
}
