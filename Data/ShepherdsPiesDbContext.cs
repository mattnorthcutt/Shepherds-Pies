using ShepherdsPies.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace ShepherdsPies.Data;
public class ShepherdsPiesDbContext : IdentityDbContext<IdentityUser>
{
    private readonly IConfiguration _configuration;
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Pizza> Pizzas { get; set; }
    public DbSet<Topping> Toppings { get; set; }
    public DbSet<PizzaTopping> PizzaToppings { get; set; }

    public ShepherdsPiesDbContext(DbContextOptions<ShepherdsPiesDbContext> context, IConfiguration config) : base(context)
    {
        _configuration = config;
    }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<IdentityRole>().HasData(new IdentityRole
    {
      Id = "c3aaeb97-d2ba-4a53-a521-4eea61e59b35",
      Name = "Admin",
      NormalizedName = "admin"
    });

    modelBuilder.Entity<IdentityUser>().HasData(new IdentityUser
    {
      Id = "dbc40bc6-0829-4ac5-a3ed-180f5e916a5f",
      UserName = "Administrator",
      Email = "admina@strator.comx",
      PasswordHash = new PasswordHasher<IdentityUser>().HashPassword(null, _configuration["AdminPassword"])
    },
    new IdentityUser
    {
      Id = "a1111111-2222-3333-4444-555555555555",
      UserName = "shepherdpie",
      Email = "shep@shepherdpies.comx",
      PasswordHash = new PasswordHasher<IdentityUser>().HashPassword(null, _configuration["AdminPassword"])
    });

    modelBuilder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
    {
      RoleId = "c3aaeb97-d2ba-4a53-a521-4eea61e59b35",
      UserId = "dbc40bc6-0829-4ac5-a3ed-180f5e916a5f"
    });
    modelBuilder.Entity<Employee>().HasData(new Employee
    {
      Id = 1,
      IdentityUserId = "dbc40bc6-0829-4ac5-a3ed-180f5e916a5f",
      FirstName = "Admina",
      LastName = "Strator",
      Address = "101 Main Street",
    },
    new Employee
    {
      Id = 2,
        IdentityUserId = "a1111111-2222-3333-4444-555555555555",
        FirstName = "Pie",
        LastName = "Shepherd",
        Address = "102 Main Street",
    });

    modelBuilder.Entity<Topping>().HasData(
        new Topping { Id = 1, Name = "sausage",      Price = 0.50m },
        new Topping { Id = 2, Name = "pepperoni",    Price = 0.50m },
        new Topping { Id = 3, Name = "mushroom",     Price = 0.50m },
        new Topping { Id = 4, Name = "onion",        Price = 0.50m },
        new Topping { Id = 5, Name = "green pepper", Price = 0.50m },
        new Topping { Id = 6, Name = "black olive",  Price = 0.50m },
        new Topping { Id = 7, Name = "basil",        Price = 0.50m },
        new Topping { Id = 8, Name = "extra cheese", Price = 0.50m }
    );

    modelBuilder.Entity<Order>().HasData(
        new Order
        {
            Id = 1,
            OrderDateTime = new DateTime(2025, 1, 1, 18, 30, 0),
            IsDelivery = false,
            TableNumber = 5,
            DeliverySurcharge = 0m,
            TipAmount = 5.00m,
            TakenByEmployeeId = 1,
            DeliveryEmployeeId = null,
            Status = "Open"
        },
        new Order
        {
            Id = 2,
            OrderDateTime = new DateTime(2025, 1, 1, 19, 15, 0),
            IsDelivery = true,
            TableNumber = null,
            DeliverySurcharge = 5.00m, 
            TipAmount = null,           
            TakenByEmployeeId = 1,
            DeliveryEmployeeId = 2,     
            Status = "Open"
        }
    );

    modelBuilder.Entity<Pizza>().HasData(
        new Pizza
        {
            Id = 1,
            OrderId = 1,
            Size = "Medium (14\")",
            BasePrice = 12.00m,
            CheeseOption = "Four Cheese",
            SauceOption = "Marinara"
        },
        new Pizza
        {
            Id = 2,
            OrderId = 1,
            Size = "Small (10\")",
            BasePrice = 10.00m,
            CheeseOption = "Vegan",
            SauceOption = "Garlic White"
        },
        new Pizza
        {
            Id = 3,
            OrderId = 2,
            Size = "Large (18\")",
            BasePrice = 15.00m,
            CheeseOption = "Buffalo Mozzarella",
            SauceOption = "Arrabbiata"
        }
    );

    modelBuilder.Entity<PizzaTopping>().HasData(
        new PizzaTopping { Id = 1, PizzaId = 1, ToppingId = 1 },
        new PizzaTopping { Id = 2, PizzaId = 1, ToppingId = 7 },

        new PizzaTopping { Id = 3, PizzaId = 2, ToppingId = 3 },
        new PizzaTopping { Id = 4, PizzaId = 2, ToppingId = 4 },

        new PizzaTopping { Id = 5, PizzaId = 3, ToppingId = 2 },
        new PizzaTopping { Id = 6, PizzaId = 3, ToppingId = 8 }
    ); 
  }
}
