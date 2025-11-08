namespace ShepherdsPies.Models;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDateTime { get; set; }
    public bool IsDelivery { get; set; }
    public int? TableNumber { get; set; }
    public decimal DeliverySurcharge { get; set; }
    public decimal? TipAmount { get; set; }
    public int TakenByEmployeeId { get; set; }
    public Employee TakenByEmployee { get; set; }
    public int? DeliveryEmployeeId { get; set; }
    public Employee DeliveryEmployee { get; set; }
    public string Status { get; set; } 
    public List<Pizza> Pizzas { get; set; } = new();
}
