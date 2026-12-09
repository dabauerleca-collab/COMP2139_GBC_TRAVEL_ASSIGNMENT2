using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace COMP2139_GBC_TRAVEL.Migrations
{
    /// <inheritdoc />
    public partial class AddCarRentals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CarRentals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Company = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Model = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CarType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    PickupLocation = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PricePerDay = table.Column<decimal>(type: "TEXT", nullable: false),
                    CarsAvailable = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarRentals", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "CarRentals",
                columns: new[] { "Id", "CarType", "CarsAvailable", "Company", "Model", "PickupLocation", "PricePerDay" },
                values: new object[,]
                {
                    { 1, "Economy", 10, "Enterprise", "Toyota Corolla", "Toronto", 45.00m },
                    { 2, "Compact", 8, "Hertz", "Honda Civic", "Vancouver", 55.00m },
                    { 3, "SUV", 6, "Avis", "Toyota RAV4", "Calgary", 85.00m },
                    { 4, "Sedan", 12, "Budget", "Hyundai Elantra", "Montreal", 50.00m },
                    { 5, "SUV", 5, "National", "Ford Explorer", "Halifax", 95.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarRentals");
        }
    }
}
