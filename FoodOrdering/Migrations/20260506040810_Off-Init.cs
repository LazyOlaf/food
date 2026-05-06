using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodOrdering.Migrations
{
    /// <inheritdoc />
    public partial class OffInit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "restaurants",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "cuisine", "service" },
                values: new object[] { "Bangladeshi", "Restaurant" });

            migrationBuilder.UpdateData(
                table: "restaurants",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "cuisine", "service" },
                values: new object[] { "Bangladeshi", "Restaurant" });

            migrationBuilder.UpdateData(
                table: "restaurants",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "cuisine", "service" },
                values: new object[] { "American", "Fast Food" });

            migrationBuilder.UpdateData(
                table: "restaurants",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "cuisine", "service" },
                values: new object[] { "Fusion", "Fast Food" });

            migrationBuilder.UpdateData(
                table: "restaurants",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "cuisine", "service" },
                values: new object[] { "Italian", "Pizzaria" });

            migrationBuilder.UpdateData(
                table: "restaurants",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "cuisine", "service" },
                values: new object[] { "Multi-Cuisine", "Lounge" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "restaurants",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "cuisine", "service" },
                values: new object[] { "Kacchi, Bangladeshi", "Dine-in, Takeaway, Delivery" });

            migrationBuilder.UpdateData(
                table: "restaurants",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "cuisine", "service" },
                values: new object[] { "Bangladeshi, Kebab", "Dine-in, Takeaway, Delivery" });

            migrationBuilder.UpdateData(
                table: "restaurants",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "cuisine", "service" },
                values: new object[] { "Burgers, Fast Food", "Dine-in, Takeaway, Delivery" });

            migrationBuilder.UpdateData(
                table: "restaurants",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "cuisine", "service" },
                values: new object[] { "Fast Food, Wraps", "Dine-in, Takeaway, Delivery" });

            migrationBuilder.UpdateData(
                table: "restaurants",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "cuisine", "service" },
                values: new object[] { "Italian, Pizza", "Dine-in, Takeaway, Delivery" });

            migrationBuilder.UpdateData(
                table: "restaurants",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "cuisine", "service" },
                values: new object[] { "Continental, Cafe", "Dine-in, Takeaway, Delivery" });
        }
    }
}
