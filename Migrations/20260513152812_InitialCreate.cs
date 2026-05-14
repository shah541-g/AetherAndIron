using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 

namespace AetherAndIron.Migrations
{
    
    public partial class InitialCreate : Migration
    {
        
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ArtifactPowerLevel = table.Column<int>(type: "int", nullable: true),
                    Condition = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Sales",
                columns: table => new
                {
                    SaleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    SaleDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    InvoicePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sales", x => x.SaleId);
                    table.ForeignKey(
                        name: "FK_Sales_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SaleDetails",
                columns: table => new
                {
                    DetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SaleId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleDetails", x => x.DetailId);
                    table.ForeignKey(
                        name: "FK_SaleDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleDetails_Sales_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sales",
                        principalColumn: "SaleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "ArtifactPowerLevel", "Category", "Condition", "ExpiryDate", "ItemName", "Price", "StockQuantity" },
                values: new object[,]
                {
                    { 1, 7, "Clockwork", "Pristine", null, "Chrono-Escapement Pocketwatch", 299.99m, 10 },
                    { 2, 9, "Clockwork", "Good", null, "Aetheric Levitation Core", 899.50m, 4 },
                    { 3, 6, "Clockwork", "Good", null, "Steam-Powered Gauntlet", 449.99m, 8 },
                    { 4, 5, "Clockwork", "Pristine", null, "Perpetual Motion Compass", 175.00m, 15 },
                    { 5, 6, "Clockwork", "Fair", null, "Gear-Driven Navigation Sextant", 320.00m, 6 },
                    { 6, null, "Alchemical", "Good", new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aether Healing Potion", 49.99m, 50 },
                    { 7, null, "Alchemical", "Pristine", new DateTime(2025, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Transmutation Oil (Grade A)", 120.00m, 15 },
                    { 8, null, "Alchemical", "Pristine", new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vial of Phosphorescent Elixir", 45.00m, 30 },
                    { 9, null, "Alchemical", "Pristine", new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Philosopher's Catalyst", 310.00m, 7 },
                    { 10, null, "Alchemical", "Good", new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "Smelling Salts of Clarity", 22.50m, 60 },
                    { 11, 9, "Relic", "Fair", null, "Ancient Iron Relic", 599.99m, 5 },
                    { 12, 8, "Relic", "Worn", null, "Ancient Cogsworth Relic", 750.00m, 3 },
                    { 13, 10, "Relic", "Fair", null, "Iron Golem Heart Crystal", 1200.00m, 1 },
                    { 14, 7, "Relic", "Worn", null, "Runed Boilerplate Fragment", 430.00m, 4 },
                    { 15, 10, "Automaton", "Pristine", null, "Brass Automaton Mk-III", 2499.00m, 2 },
                    { 16, 4, "Automaton", "Good", null, "Clockwork Courier Sparrow", 389.00m, 7 },
                    { 17, 6, "Automaton", "Fair", null, "Steam Butler Unit (Refurbished)", 1150.00m, 3 },
                    { 18, null, "Other", "Pristine", null, "Gear & Sprocket Repair Kit", 25.00m, 50 },
                    { 19, null, "Other", "Pristine", null, "Leather Carrying Satchel (Brass Clasps)", 65.00m, 20 },
                    { 20, null, "Other", "Good", null, "Aether-Grade Lubricating Oil (1L)", 18.00m, 80 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Age", "CreatedAt", "FullName", "Password", "PhoneNumber", "Role", "Username" },
                values: new object[,]
                {
                    { 1, 30, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super Administrator", "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9", "03001234567", "SuperAdmin", "admin" },
                    { 2, 34, new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Victoria Hunt", "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9", "03011112233", "Admin", "victoria_hunt" },
                    { 3, 28, new DateTime(2024, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Edmund Brassworth", "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9", "03022223344", "Cashier", "edmund_brass" },
                    { 4, 25, new DateTime(2024, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Isolde Vane", "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9", "03033334455", "Cashier", "isolde_vane" },
                    { 5, 40, new DateTime(2024, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Percival Ashford", "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9", "03044445566", "Admin", "percival_ash" }
                });

            migrationBuilder.InsertData(
                table: "Sales",
                columns: new[] { "SaleId", "InvoicePath", "SaleDate", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, "Invoices/INV-0001.pdf", new DateTime(2024, 6, 10, 10, 30, 0, 0, DateTimeKind.Unspecified), 399.98m, 3 },
                    { 2, "Invoices/INV-0002.pdf", new DateTime(2024, 6, 11, 14, 15, 0, 0, DateTimeKind.Unspecified), 949.49m, 3 },
                    { 3, "Invoices/INV-0003.pdf", new DateTime(2024, 7, 3, 9, 0, 0, 0, DateTimeKind.Unspecified), 2499.00m, 4 },
                    { 4, "Invoices/INV-0004.pdf", new DateTime(2024, 8, 22, 16, 45, 0, 0, DateTimeKind.Unspecified), 1375.99m, 4 },
                    { 5, "Invoices/INV-0005.pdf", new DateTime(2024, 9, 5, 11, 0, 0, 0, DateTimeKind.Unspecified), 530.00m, 3 },
                    { 6, "Invoices/INV-0006.pdf", new DateTime(2024, 10, 1, 13, 30, 0, 0, DateTimeKind.Unspecified), 375.00m, 4 }
                });

            migrationBuilder.InsertData(
                table: "SaleDetails",
                columns: new[] { "DetailId", "ProductId", "Quantity", "SaleId", "Subtotal", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 6, 2, 1, 99.98m, 49.99m },
                    { 2, 1, 1, 1, 299.99m, 299.99m },
                    { 3, 2, 1, 2, 899.50m, 899.50m },
                    { 4, 6, 1, 2, 49.99m, 49.99m },
                    { 5, 15, 1, 3, 2499.00m, 2499.00m },
                    { 6, 13, 1, 4, 1200.00m, 1200.00m },
                    { 7, 18, 7, 4, 175.00m, 25.00m },
                    { 8, 9, 1, 5, 310.00m, 310.00m },
                    { 9, 7, 1, 5, 120.00m, 120.00m },
                    { 10, 20, 2, 5, 36.00m, 18.00m },
                    { 11, 19, 1, 6, 65.00m, 65.00m },
                    { 12, 8, 3, 6, 135.00m, 45.00m },
                    { 13, 4, 1, 6, 175.00m, 175.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_SaleDetails_ProductId",
                table: "SaleDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleDetails_SaleId",
                table: "SaleDetails",
                column: "SaleId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_UserId",
                table: "Sales",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SaleDetails");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Sales");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
