using FoodOrdering.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodOrdering.Data
{
    public static class DatabaseSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Restaurants>().HasData(
                new Restaurants { Id = 1, ShopId = 101, ShopName = "Sultan's Dine", Location = "Gulshan, Dhaka", service = "Dine-in, Takeaway, Delivery", cuisine = "Kacchi, Bangladeshi" },
                new Restaurants { Id = 2, ShopId = 102, ShopName = "Star Kabab & Restaurant", Location = "Dhanmondi, Dhaka", service = "Dine-in, Takeaway, Delivery", cuisine = "Bangladeshi, Kebab" },
                new Restaurants { Id = 3, ShopId = 103, ShopName = "Chillox", Location = "Banani, Dhaka", service = "Dine-in, Takeaway, Delivery", cuisine = "Burgers, Fast Food" },
                new Restaurants { Id = 4, ShopId = 104, ShopName = "Khana's", Location = "Uttara, Dhaka", service = "Dine-in, Takeaway, Delivery", cuisine = "Fast Food, Wraps" },
                new Restaurants { Id = 5, ShopId = 105, ShopName = "Pizza Roma", Location = "Bashundhara R/A, Dhaka", service = "Dine-in, Takeaway, Delivery", cuisine = "Italian, Pizza" },
                new Restaurants { Id = 6, ShopId = 106, ShopName = "The Green Lounge", Location = "Mirpur, Dhaka", service = "Dine-in, Takeaway, Delivery", cuisine = "Continental, Cafe" }
            );

            modelBuilder.Entity<MenuItems>().HasData(
                new MenuItems { Id = 1, ShopId = 101, ItemId = 1001, ItemName = "Kacchi Biriyani", Ingredients = "Basmati rice, mutton, potato, spices", Price = 420.00m },
                new MenuItems { Id = 2, ShopId = 101, ItemId = 1002, ItemName = "Morog Polao", Ingredients = "Polao rice, chicken, yogurt, spices", Price = 360.00m },
                new MenuItems { Id = 3, ShopId = 101, ItemId = 1003, ItemName = "Beef Tehari", Ingredients = "Rice, beef, mustard oil, spices", Price = 280.00m },
                new MenuItems { Id = 4, ShopId = 101, ItemId = 1004, ItemName = "Chicken Roast", Ingredients = "Chicken, yogurt, onion, spices", Price = 220.00m },
                new MenuItems { Id = 5, ShopId = 101, ItemId = 1005, ItemName = "Borhani", Ingredients = "Yogurt, mint, coriander, spices", Price = 80.00m },
                new MenuItems { Id = 6, ShopId = 102, ItemId = 2001, ItemName = "Beef Kebab", Ingredients = "Beef, onion, coriander, spices", Price = 180.00m },
                new MenuItems { Id = 7, ShopId = 102, ItemId = 2002, ItemName = "Chicken Chap", Ingredients = "Chicken, flour, egg, spices", Price = 170.00m },
                new MenuItems { Id = 8, ShopId = 102, ItemId = 2003, ItemName = "Mutton Rezala", Ingredients = "Mutton, yogurt, cashew, spices", Price = 340.00m },
                new MenuItems { Id = 9, ShopId = 102, ItemId = 2004, ItemName = "Plain Paratha", Ingredients = "Flour, oil, salt", Price = 35.00m },
                new MenuItems { Id = 10, ShopId = 102, ItemId = 2005, ItemName = "Falooda", Ingredients = "Milk, vermicelli, jelly, ice cream", Price = 150.00m },
                new MenuItems { Id = 11, ShopId = 103, ItemId = 3001, ItemName = "Beef Cheese Burger", Ingredients = "Beef patty, cheese, lettuce, sauce, bun", Price = 290.00m },
                new MenuItems { Id = 12, ShopId = 103, ItemId = 3002, ItemName = "Chicken Burger", Ingredients = "Chicken patty, lettuce, mayo, bun", Price = 240.00m },
                new MenuItems { Id = 13, ShopId = 103, ItemId = 3003, ItemName = "Naga Drumsticks", Ingredients = "Chicken drumsticks, naga sauce, spices", Price = 260.00m },
                new MenuItems { Id = 14, ShopId = 103, ItemId = 3004, ItemName = "Loaded Fries", Ingredients = "Fries, cheese sauce, chicken bits, seasoning", Price = 190.00m },
                new MenuItems { Id = 15, ShopId = 103, ItemId = 3005, ItemName = "Chocolate Shake", Ingredients = "Milk, chocolate, ice cream", Price = 170.00m },
                new MenuItems { Id = 16, ShopId = 104, ItemId = 4001, ItemName = "Chicken Shawarma", Ingredients = "Chicken, pita bread, garlic sauce, vegetables", Price = 160.00m },
                new MenuItems { Id = 17, ShopId = 104, ItemId = 4002, ItemName = "Beef Cheese Wrap", Ingredients = "Beef, cheese, tortilla, sauce", Price = 220.00m },
                new MenuItems { Id = 18, ShopId = 104, ItemId = 4003, ItemName = "BBQ Chicken Sub", Ingredients = "Chicken, BBQ sauce, lettuce, sub bread", Price = 250.00m },
                new MenuItems { Id = 19, ShopId = 104, ItemId = 4004, ItemName = "French Fries", Ingredients = "Potato, oil, seasoning", Price = 120.00m },
                new MenuItems { Id = 20, ShopId = 104, ItemId = 4005, ItemName = "Lemon Mint", Ingredients = "Lemon, mint, sugar, soda", Price = 110.00m },
                new MenuItems { Id = 21, ShopId = 105, ItemId = 5001, ItemName = "Margherita Pizza", Ingredients = "Pizza dough, tomato sauce, mozzarella, basil", Price = 520.00m },
                new MenuItems { Id = 22, ShopId = 105, ItemId = 5002, ItemName = "Pepperoni Pizza", Ingredients = "Pizza dough, pepperoni, mozzarella, tomato sauce", Price = 680.00m },
                new MenuItems { Id = 23, ShopId = 105, ItemId = 5003, ItemName = "Chicken Alfredo Pasta", Ingredients = "Pasta, chicken, cream sauce, parmesan", Price = 460.00m },
                new MenuItems { Id = 24, ShopId = 105, ItemId = 5004, ItemName = "Garlic Bread", Ingredients = "Bread, garlic butter, herbs", Price = 180.00m },
                new MenuItems { Id = 25, ShopId = 105, ItemId = 5005, ItemName = "Tiramisu", Ingredients = "Mascarpone, coffee, cocoa, ladyfingers", Price = 260.00m },
                new MenuItems { Id = 26, ShopId = 106, ItemId = 6001, ItemName = "Grilled Chicken Steak", Ingredients = "Chicken breast, vegetables, pepper sauce", Price = 480.00m },
                new MenuItems { Id = 27, ShopId = 106, ItemId = 6002, ItemName = "Cream of Mushroom Soup", Ingredients = "Mushroom, cream, garlic, herbs", Price = 220.00m },
                new MenuItems { Id = 28, ShopId = 106, ItemId = 6003, ItemName = "Club Sandwich", Ingredients = "Bread, chicken, egg, lettuce, mayo", Price = 300.00m },
                new MenuItems { Id = 29, ShopId = 106, ItemId = 6004, ItemName = "Chicken Caesar Salad", Ingredients = "Chicken, lettuce, parmesan, croutons, dressing", Price = 350.00m },
                new MenuItems { Id = 30, ShopId = 106, ItemId = 6005, ItemName = "Iced Latte", Ingredients = "Espresso, milk, ice", Price = 190.00m }
            );
        }
    }
}
