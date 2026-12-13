namespace BistroCore.Api.DTOs;

public class DishDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int PrepTimeMinutes { get; set; }
    public bool IsAvailable { get; set; }
}

public class CreateDishDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int PrepTimeMinutes { get; set; } = 15;
    public bool IsAvailable { get; set; } = true;
}

public class UpdateDishDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int PrepTimeMinutes { get; set; } = 15;
    public bool IsAvailable { get; set; } = true;
}
