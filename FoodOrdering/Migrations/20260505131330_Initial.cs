using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FoodOrdering.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "menuItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShopId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ingredients = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_menuItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "restaurants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShopId = table.Column<int>(type: "int", nullable: false),
                    ShopName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    service = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    cuisine = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_restaurants", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "menuItems",
                columns: new[] { "Id", "Ingredients", "ItemId", "ItemName", "Price", "ShopId" },
                values: new object[,]
                {
                    { 1, "Basmati rice, mutton, potato, spices", 1001, "Kacchi Biriyani", 420.00m, 101 },
                    { 2, "Polao rice, chicken, yogurt, spices", 1002, "Morog Polao", 360.00m, 101 },
                    { 3, "Rice, beef, mustard oil, spices", 1003, "Beef Tehari", 280.00m, 101 },
                    { 4, "Chicken, yogurt, onion, spices", 1004, "Chicken Roast", 220.00m, 101 },
                    { 5, "Yogurt, mint, coriander, spices", 1005, "Borhani", 80.00m, 101 },
                    { 6, "Beef, onion, coriander, spices", 2001, "Beef Kebab", 180.00m, 102 },
                    { 7, "Chicken, flour, egg, spices", 2002, "Chicken Chap", 170.00m, 102 },
                    { 8, "Mutton, yogurt, cashew, spices", 2003, "Mutton Rezala", 340.00m, 102 },
                    { 9, "Flour, oil, salt", 2004, "Plain Paratha", 35.00m, 102 },
                    { 10, "Milk, vermicelli, jelly, ice cream", 2005, "Falooda", 150.00m, 102 },
                    { 11, "Beef patty, cheese, lettuce, sauce, bun", 3001, "Beef Cheese Burger", 290.00m, 103 },
                    { 12, "Chicken patty, lettuce, mayo, bun", 3002, "Chicken Burger", 240.00m, 103 },
                    { 13, "Chicken drumsticks, naga sauce, spices", 3003, "Naga Drumsticks", 260.00m, 103 },
                    { 14, "Fries, cheese sauce, chicken bits, seasoning", 3004, "Loaded Fries", 190.00m, 103 },
                    { 15, "Milk, chocolate, ice cream", 3005, "Chocolate Shake", 170.00m, 103 },
                    { 16, "Chicken, pita bread, garlic sauce, vegetables", 4001, "Chicken Shawarma", 160.00m, 104 },
                    { 17, "Beef, cheese, tortilla, sauce", 4002, "Beef Cheese Wrap", 220.00m, 104 },
                    { 18, "Chicken, BBQ sauce, lettuce, sub bread", 4003, "BBQ Chicken Sub", 250.00m, 104 },
                    { 19, "Potato, oil, seasoning", 4004, "French Fries", 120.00m, 104 },
                    { 20, "Lemon, mint, sugar, soda", 4005, "Lemon Mint", 110.00m, 104 },
                    { 21, "Pizza dough, tomato sauce, mozzarella, basil", 5001, "Margherita Pizza", 520.00m, 105 },
                    { 22, "Pizza dough, pepperoni, mozzarella, tomato sauce", 5002, "Pepperoni Pizza", 680.00m, 105 },
                    { 23, "Pasta, chicken, cream sauce, parmesan", 5003, "Chicken Alfredo Pasta", 460.00m, 105 },
                    { 24, "Bread, garlic butter, herbs", 5004, "Garlic Bread", 180.00m, 105 },
                    { 25, "Mascarpone, coffee, cocoa, ladyfingers", 5005, "Tiramisu", 260.00m, 105 },
                    { 26, "Chicken breast, vegetables, pepper sauce", 6001, "Grilled Chicken Steak", 480.00m, 106 },
                    { 27, "Mushroom, cream, garlic, herbs", 6002, "Cream of Mushroom Soup", 220.00m, 106 },
                    { 28, "Bread, chicken, egg, lettuce, mayo", 6003, "Club Sandwich", 300.00m, 106 },
                    { 29, "Chicken, lettuce, parmesan, croutons, dressing", 6004, "Chicken Caesar Salad", 350.00m, 106 },
                    { 30, "Espresso, milk, ice", 6005, "Iced Latte", 190.00m, 106 }
                });

            migrationBuilder.InsertData(
                table: "restaurants",
                columns: new[] { "Id", "Location", "ShopId", "ShopName", "cuisine", "service" },
                values: new object[,]
                {
                    { 1, "Gulshan, Dhaka", 101, "Sultan's Dine", "Kacchi, Bangladeshi", "Dine-in, Takeaway, Delivery" },
                    { 2, "Dhanmondi, Dhaka", 102, "Star Kabab & Restaurant", "Bangladeshi, Kebab", "Dine-in, Takeaway, Delivery" },
                    { 3, "Banani, Dhaka", 103, "Chillox", "Burgers, Fast Food", "Dine-in, Takeaway, Delivery" },
                    { 4, "Uttara, Dhaka", 104, "Khana's", "Fast Food, Wraps", "Dine-in, Takeaway, Delivery" },
                    { 5, "Bashundhara R/A, Dhaka", 105, "Pizza Roma", "Italian, Pizza", "Dine-in, Takeaway, Delivery" },
                    { 6, "Mirpur, Dhaka", 106, "The Green Lounge", "Continental, Cafe", "Dine-in, Takeaway, Delivery" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "menuItems");

            migrationBuilder.DropTable(
                name: "restaurants");
        }
    }
}
