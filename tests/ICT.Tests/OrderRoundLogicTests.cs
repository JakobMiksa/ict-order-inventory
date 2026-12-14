using ICT.BusinessLogic;
using ICT.Model;

namespace ICT.Tests;

public class OrderRoundLogicTests
{
    [Fact]
    public void Create_WithDeadlineBeforeStart_IsRejected()
    {
        OrderRoundLogic logic = new OrderRoundLogic("Server=ikke-brugt");
        OrderRound round = new OrderRound { Start = new DateTime(2026, 12, 17, 12, 0, 0), Deadline = new DateTime(2026, 12, 10, 12, 0, 0) };

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => logic.Create(round));

        Assert.Equal("Fristen skal være efter starten.", ex.Message);
    }

    [Fact]
    public void Create_WithDeadlineEqualToStart_IsRejected()
    {
        OrderRoundLogic logic = new OrderRoundLogic("Server=ikke-brugt");
        DateTime time = new DateTime(2026, 12, 17, 12, 0, 0);
        OrderRound round = new OrderRound { Start = time, Deadline = time };

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => logic.Create(round));

        Assert.Equal("Fristen skal være efter starten.", ex.Message);
    }
}
