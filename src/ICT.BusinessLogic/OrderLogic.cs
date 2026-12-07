using ICT.DataAccess;
using ICT.Model;

namespace ICT.BusinessLogic;

public class OrderLogic
{
    private readonly OrderAccess _orderAccess;
    private readonly OrderRoundAccess _orderRoundAccess;

    public OrderLogic(string connectionString)
    {
        _orderAccess = new OrderAccess(connectionString);
        _orderRoundAccess = new OrderRoundAccess(connectionString);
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
        order.OrderDate = DateTime.Now;
        order.Id = _orderAccess.Create(order);
        return order.Id;
    }

    public List<Order> GetForMember(int memberId)
    {
        return _orderAccess.GetByMember(memberId);
    }
}
