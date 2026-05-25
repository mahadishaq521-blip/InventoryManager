using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryManager.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id            = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    Name          = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Category      = table.Column<string>(type: "nvarchar(50)",  maxLength: 50,  nullable: false),
                    Price         = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    Description   = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CreatedAt     = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_Products", x => x.Id));

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Name", "Category", "Price", "StockQuantity", "Description", "CreatedAt" },
                values: new object[,]
                {
                    { 1, "Wireless Keyboard", "Electronics", 49.99m,  50,  "Compact wireless keyboard with USB receiver", new DateTime(2025, 1, 1) },
                    { 2, "Office Chair",      "Furniture",   199.00m, 15,  "Ergonomic chair with lumbar support",          new DateTime(2025, 1, 2) },
                    { 3, "Water Bottle",      "Lifestyle",   14.99m,  120, "Stainless steel insulated bottle 1L",          new DateTime(2025, 1, 3) },
                    { 4, "USB-C Hub",         "Electronics", 34.95m,  8,   "7-in-1 hub with HDMI and SD card slot",        new DateTime(2025, 1, 4) }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Products");
        }
    }
}
