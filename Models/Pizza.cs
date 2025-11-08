namespace ShepherdsPies.Models;

public class Pizza
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; }
    public string Size { get; set; }
    public decimal BasePrice { get; set; } 
    public string CheeseOption { get; set; }    
    public string SauceOption { get; set; } 
    public List<PizzaTopping> PizzaToppings { get; set; } = new();
}
