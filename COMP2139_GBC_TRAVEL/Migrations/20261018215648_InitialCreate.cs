using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace COMP2139_GBC_TRAVEL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Flights",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Airline = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    FlightNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Origin = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Destination = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DepartureDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ArrivalDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    SeatsAvailable = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Flights", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hotels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    StarRating = table.Column<int>(type: "integer", nullable: false),
                    PricePerNight = table.Column<decimal>(type: "numeric", nullable: false),
                    RoomsAvailable = table.Column<int>(type: "integer", nullable: false),
                    Amenities = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hotels", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "Id", "Airline", "ArrivalDate", "DepartureDate", "Destination", "FlightNumber", "Origin", "Price", "SeatsAvailable" },
                values: new object[,]
                {
                    { 1, "Air Canada", new DateTime(2026, 11, 10, 10, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 10, 8, 0, 0, 0, DateTimeKind.Utc), "Vancouver", "AC101", "Toronto", 450m, 42 },
                    { 2, "WestJet", new DateTime(2026, 11, 12, 12, 45, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 12, 10, 30, 0, 0, DateTimeKind.Utc), "Calgary", "WS205", "Toronto", 350m, 35 },
                    { 3, "Air Canada", new DateTime(2026, 11, 15, 14, 20, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 15, 13, 0, 0, 0, DateTimeKind.Utc), "Montreal", "AC303", "Toronto", 220m, 28 },
                    { 4, "Porter Airlines", new DateTime(2026, 11, 18, 16, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 18, 15, 30, 0, 0, DateTimeKind.Utc), "Ottawa", "PD410", "Toronto", 180m, 20 },
                    { 5, "WestJet", new DateTime(2026, 11, 20, 20, 10, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 20, 18, 0, 0, 0, DateTimeKind.Utc), "Halifax", "WS550", "Toronto", 300m, 31 }
                });

            migrationBuilder.InsertData(
                table: "Hotels",
                columns: new[] { "Id", "Amenities", "City", "Country", "Name", "PricePerNight", "RoomsAvailable", "StarRating" },
                values: new object[,]
                {
                    { 1, "Free Wi-Fi, Pool, Fitness Centre, Restaurant", "Toronto", "Canada", "Maple Leaf Hotel", 220m, 15, 4 },
                    { 2, "Free Wi-Fi, Ocean View, Spa, Pool, Restaurant", "Vancouver", "Canada", "Pacific View Hotel", 350m, 10, 5 },
                    { 3, "Free Wi-Fi, Parking, Fitness Centre, Breakfast", "Calgary", "Canada", "Mountain Lodge", 190m, 20, 4 },
                    { 4, "Free Wi-Fi, Breakfast, Restaurant", "Montreal", "Canada", "Old Montreal Inn", 160m, 12, 3 },
                    { 5, "Free Wi-Fi, Harbour View, Fitness Centre, Restaurant", "Halifax", "Canada", "Harbour Hotel", 200m, 18, 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Flights");

            migrationBuilder.DropTable(
                name: "Hotels");
        }
    }
}
