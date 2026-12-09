using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace COMP2139_GBC_TRAVEL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateFlightAndHotelData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ArrivalDate", "DepartureDate" },
                values: new object[] { new DateTime(2027, 1, 10, 10, 15, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 10, 8, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ArrivalDate", "DepartureDate" },
                values: new object[] { new DateTime(2027, 1, 12, 12, 45, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 12, 10, 30, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ArrivalDate", "DepartureDate" },
                values: new object[] { new DateTime(2027, 1, 15, 14, 20, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 15, 13, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ArrivalDate", "DepartureDate" },
                values: new object[] { new DateTime(2027, 1, 18, 16, 35, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 18, 15, 30, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ArrivalDate", "DepartureDate" },
                values: new object[] { new DateTime(2027, 1, 20, 20, 10, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 20, 18, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Amenities", "PricePerNight", "RoomsAvailable" },
                values: new object[] { "Free Wi-Fi, Pool, Fitness Centre, Restaurant, Parking", 230m, 18 });

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Amenities", "PricePerNight", "RoomsAvailable" },
                values: new object[] { "Free Wi-Fi, Ocean View, Spa, Pool, Restaurant, Parking", 375m, 12 });

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Amenities", "PricePerNight", "RoomsAvailable" },
                values: new object[] { "Free Wi-Fi, Parking, Fitness Centre, Breakfast, Mountain View", 205m, 22 });

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Amenities", "PricePerNight", "RoomsAvailable" },
                values: new object[] { "Free Wi-Fi, Breakfast, Restaurant, Parking", 175m, 15 });

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Amenities", "PricePerNight", "RoomsAvailable" },
                values: new object[] { "Free Wi-Fi, Harbour View, Fitness Centre, Restaurant, Breakfast", 215m, 20 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ArrivalDate", "DepartureDate" },
                values: new object[] { new DateTime(2026, 11, 10, 10, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 10, 8, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ArrivalDate", "DepartureDate" },
                values: new object[] { new DateTime(2026, 11, 12, 12, 45, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 12, 10, 30, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ArrivalDate", "DepartureDate" },
                values: new object[] { new DateTime(2026, 11, 15, 14, 20, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 15, 13, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ArrivalDate", "DepartureDate" },
                values: new object[] { new DateTime(2026, 11, 18, 16, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 18, 15, 30, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ArrivalDate", "DepartureDate" },
                values: new object[] { new DateTime(2026, 11, 20, 20, 10, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 20, 18, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Amenities", "PricePerNight", "RoomsAvailable" },
                values: new object[] { "Free Wi-Fi, Pool, Fitness Centre, Restaurant", 220m, 15 });

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Amenities", "PricePerNight", "RoomsAvailable" },
                values: new object[] { "Free Wi-Fi, Ocean View, Spa, Pool, Restaurant", 350m, 10 });

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Amenities", "PricePerNight", "RoomsAvailable" },
                values: new object[] { "Free Wi-Fi, Parking, Fitness Centre, Breakfast", 190m, 20 });

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Amenities", "PricePerNight", "RoomsAvailable" },
                values: new object[] { "Free Wi-Fi, Breakfast, Restaurant", 160m, 12 });

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Amenities", "PricePerNight", "RoomsAvailable" },
                values: new object[] { "Free Wi-Fi, Harbour View, Fitness Centre, Restaurant", 200m, 18 });
        }
    }
}
