using ICT.DataAccess;
using ICT.Model;

namespace ICT.BusinessLogic;

public class OrderRoundLogic
{
    private readonly OrderRoundAccess _orderRoundAccess;

    public OrderRoundLogic(string connectionString)
    {
        _orderRoundAccess = new OrderRoundAccess(connectionString);
    }

    public List<OrderRound> GetAll()
    {
        return _orderRoundAccess.GetAll();
    }

    public int Create(OrderRound round)
    {
        if (round.Deadline <= round.Start)
        {
            throw new InvalidOperationException("Fristen skal være efter starten.");
        }

        if (_orderRoundAccess.Overlaps(round.Start, round.Deadline))
        {
            throw new InvalidOperationException("Runden overlapper en anden runde.");
        }

        round.Id = _orderRoundAccess.Create(round);
        return round.Id;
    }

    public void Close(int roundId)
    {
        if (!_orderRoundAccess.Close(roundId))
        {
            throw new InvalidOperationException("Runden er ikke åben, så den kan ikke lukkes.");
        }
    }
}
