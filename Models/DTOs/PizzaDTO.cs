namespace ShepherdsPies.Models.DTOs;

public class PizzaDTO
{
    public int Id { get; set; }
    public string Size { get; set; }
    public decimal BasePrice { get; set; }
    public string CheeseOption { get; set; }
    public string SauceOption { get; set; }
    public List<ToppingDTO> Toppings { get; set; } = new();
}
