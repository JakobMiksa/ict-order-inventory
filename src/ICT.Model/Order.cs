namespace ICT.Model;

public class Order
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public int OrderRoundId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = "";
    public List<OrderLine> Lines { get; set; } = new List<OrderLine>();

    public decimal Total
    {
        get { return Lines.Sum(line => line.Quantity * line.UnitPrice); }
    }
}
