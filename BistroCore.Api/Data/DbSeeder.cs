using BistroCore.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BistroCore.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(RestaurantDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (!await context.Users.AnyAsync())
        {
            var hasher = new PasswordHasher<User>();

            var admin = new User
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                FullName = "Admin Manager",
                Email = "admin@bistrocore.local",
                Role = UserRole.Admin,
                DefaultAddress = "Main St, 1"
            };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

            var cook = new User
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                FullName = "Chef Gordon",
                Email = "cook@bistrocore.local",
                Role = UserRole.Cook,
                DefaultAddress = "Kitchen Ave, 5"
            };
            cook.PasswordHash = hasher.HashPassword(cook, "Cook123!");

            var courier = new User
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                FullName = "Fast Courier",
                Email = "courier@bistrocore.local",
                Role = UserRole.Courier,
                DefaultAddress = "Delivery Rd, 10"
            };
            courier.PasswordHash = hasher.HashPassword(courier, "Courier123!");

            var customer = new User
            {
                Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                FullName = "Alex Client",
                Email = "client@bistrocore.local",
                Role = UserRole.Customer,
                DefaultAddress = "Deribasivska St, 14"
            };
            customer.PasswordHash = hasher.HashPassword(customer, "Client123!");

            context.Users.AddRange(admin, cook, courier, customer);
            await context.SaveChangesAsync();
        }

        if (!await context.Dishes.AnyAsync())
        {
            context.Dishes.AddRange(
                new Dish
                {
                    Name = "Margherita Pizza",
                    Description = "San Marzano tomato sauce, fresh mozzarella, basil",
                    Category = "Pizza",
                    Price = 14.50m,
                    PrepTimeMinutes = 18,
                    IsAvailable = true
                },
                new Dish
                {
                    Name = "Double Smash Burger",
                    Description = "Two beef patties, cheddar, pickles, signature sauce, fries",
                    Category = "Burgers",
                    Price = 12.90m,
                    PrepTimeMinutes = 15,
                    IsAvailable = true
                },
                new Dish
                {
                    Name = "Caesar Salad with Chicken",
                    Description = "Romaine lettuce, grilled chicken breast, parmesan, croutons",
                    Category = "Salads",
                    Price = 10.20m,
                    PrepTimeMinutes = 10,
                    IsAvailable = true
                },
                new Dish
                {
                    Name = "Tiramisu",
                    Description = "Espresso-soaked savoiardi, mascarpone cream, cocoa",
                    Category = "Desserts",
                    Price = 6.80m,
                    PrepTimeMinutes = 5,
                    IsAvailable = true
                }
            );
            await context.SaveChangesAsync();
        }
    }
}
