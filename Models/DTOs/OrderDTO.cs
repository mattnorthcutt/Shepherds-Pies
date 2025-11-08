namespace ShepherdsPies.Models.DTOs;

public class OrderDTO
{
    public int Id { get; set; }
    public DateTime OrderDateTime { get; set; }
    public bool IsDelivery { get; set; }
    public int? TableNumber { get; set; }
    public decimal DeliverySurcharge { get; set; }
    public decimal? TipAmount { get; set; }
    public string Status { get; set; }
    public int TakenByEmployeeId { get; set; }
    public string TakenByEmployeeName { get; set; }
    public int? DeliveryEmployeeId { get; set; }
    public string? DeliveryEmployeeName { get; set; }
    public List<PizzaDTO> Pizzas { get; set; } = new();
}
