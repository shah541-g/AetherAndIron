
using System;
using AetherAndIron.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace AetherAndIron.Migrations
{
    [DbContext(typeof(AetherDbContext))]
    partial class AetherDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.7")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("AetherAndIron.Models.Product", b =>
                {
                    b.Property<int>("ProductId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("ProductId"));

                    b.Property<int?>("ArtifactPowerLevel")
                        .HasColumnType("int");

                    b.Property<string>("Category")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<string>("Condition")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<DateTime?>("ExpiryDate")
                        .HasColumnType("datetime2");

                    b.Property<string>("ItemName")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("nvarchar(150)");

                    b.Property<decimal>("Price")
                        .HasColumnType("decimal(10,2)");

                    b.Property<int>("StockQuantity")
                        .HasColumnType("int");

                    b.HasKey("ProductId");

                    b.ToTable("Products");

                    b.HasData(
                        new
                        {
                            ProductId = 1,
                            ArtifactPowerLevel = 7,
                            Category = "Clockwork",
                            Condition = "Pristine",
                            ItemName = "Chrono-Escapement Pocketwatch",
                            Price = 299.99m,
                            StockQuantity = 10
                        },
                        new
                        {
                            ProductId = 2,
                            ArtifactPowerLevel = 9,
                            Category = "Clockwork",
                            Condition = "Good",
                            ItemName = "Aetheric Levitation Core",
                            Price = 899.50m,
                            StockQuantity = 4
                        },
                        new
                        {
                            ProductId = 3,
                            ArtifactPowerLevel = 6,
                            Category = "Clockwork",
                            Condition = "Good",
                            ItemName = "Steam-Powered Gauntlet",
                            Price = 449.99m,
                            StockQuantity = 8
                        },
                        new
                        {
                            ProductId = 4,
                            ArtifactPowerLevel = 5,
                            Category = "Clockwork",
                            Condition = "Pristine",
                            ItemName = "Perpetual Motion Compass",
                            Price = 175.00m,
                            StockQuantity = 15
                        },
                        new
                        {
                            ProductId = 5,
                            ArtifactPowerLevel = 6,
                            Category = "Clockwork",
                            Condition = "Fair",
                            ItemName = "Gear-Driven Navigation Sextant",
                            Price = 320.00m,
                            StockQuantity = 6
                        },
                        new
                        {
                            ProductId = 6,
                            Category = "Alchemical",
                            Condition = "Good",
                            ExpiryDate = new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            ItemName = "Aether Healing Potion",
                            Price = 49.99m,
                            StockQuantity = 50
                        },
                        new
                        {
                            ProductId = 7,
                            Category = "Alchemical",
                            Condition = "Pristine",
                            ExpiryDate = new DateTime(2025, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            ItemName = "Transmutation Oil (Grade A)",
                            Price = 120.00m,
                            StockQuantity = 15
                        },
                        new
                        {
                            ProductId = 8,
                            Category = "Alchemical",
                            Condition = "Pristine",
                            ExpiryDate = new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            ItemName = "Vial of Phosphorescent Elixir",
                            Price = 45.00m,
                            StockQuantity = 30
                        },
                        new
                        {
                            ProductId = 9,
                            Category = "Alchemical",
                            Condition = "Pristine",
                            ExpiryDate = new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            ItemName = "Philosopher's Catalyst",
                            Price = 310.00m,
                            StockQuantity = 7
                        },
                        new
                        {
                            ProductId = 10,
                            Category = "Alchemical",
                            Condition = "Good",
                            ExpiryDate = new DateTime(2026, 3, 31, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            ItemName = "Smelling Salts of Clarity",
                            Price = 22.50m,
                            StockQuantity = 60
                        },
                        new
                        {
                            ProductId = 11,
                            ArtifactPowerLevel = 9,
                            Category = "Relic",
                            Condition = "Fair",
                            ItemName = "Ancient Iron Relic",
                            Price = 599.99m,
                            StockQuantity = 5
                        },
                        new
                        {
                            ProductId = 12,
                            ArtifactPowerLevel = 8,
                            Category = "Relic",
                            Condition = "Worn",
                            ItemName = "Ancient Cogsworth Relic",
                            Price = 750.00m,
                            StockQuantity = 3
                        },
                        new
                        {
                            ProductId = 13,
                            ArtifactPowerLevel = 10,
                            Category = "Relic",
                            Condition = "Fair",
                            ItemName = "Iron Golem Heart Crystal",
                            Price = 1200.00m,
                            StockQuantity = 1
                        },
                        new
                        {
                            ProductId = 14,
                            ArtifactPowerLevel = 7,
                            Category = "Relic",
                            Condition = "Worn",
                            ItemName = "Runed Boilerplate Fragment",
                            Price = 430.00m,
                            StockQuantity = 4
                        },
                        new
                        {
                            ProductId = 15,
                            ArtifactPowerLevel = 10,
                            Category = "Automaton",
                            Condition = "Pristine",
                            ItemName = "Brass Automaton Mk-III",
                            Price = 2499.00m,
                            StockQuantity = 2
                        },
                        new
                        {
                            ProductId = 16,
                            ArtifactPowerLevel = 4,
                            Category = "Automaton",
                            Condition = "Good",
                            ItemName = "Clockwork Courier Sparrow",
                            Price = 389.00m,
                            StockQuantity = 7
                        },
                        new
                        {
                            ProductId = 17,
                            ArtifactPowerLevel = 6,
                            Category = "Automaton",
                            Condition = "Fair",
                            ItemName = "Steam Butler Unit (Refurbished)",
                            Price = 1150.00m,
                            StockQuantity = 3
                        },
                        new
                        {
                            ProductId = 18,
                            Category = "Other",
                            Condition = "Pristine",
                            ItemName = "Gear & Sprocket Repair Kit",
                            Price = 25.00m,
                            StockQuantity = 50
                        },
                        new
                        {
                            ProductId = 19,
                            Category = "Other",
                            Condition = "Pristine",
                            ItemName = "Leather Carrying Satchel (Brass Clasps)",
                            Price = 65.00m,
                            StockQuantity = 20
                        },
                        new
                        {
                            ProductId = 20,
                            Category = "Other",
                            Condition = "Good",
                            ItemName = "Aether-Grade Lubricating Oil (1L)",
                            Price = 18.00m,
                            StockQuantity = 80
                        });
                });

            modelBuilder.Entity("AetherAndIron.Models.Sale", b =>
                {
                    b.Property<int>("SaleId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("SaleId"));

                    b.Property<string>("InvoicePath")
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<DateTime>("SaleDate")
                        .HasColumnType("datetime2");

                    b.Property<decimal>("TotalAmount")
                        .HasColumnType("decimal(10,2)");

                    b.Property<int?>("UserId")
                        .HasColumnType("int");

                    b.HasKey("SaleId");

                    b.HasIndex("UserId");

                    b.ToTable("Sales");

                    b.HasData(
                        new
                        {
                            SaleId = 1,
                            InvoicePath = "Invoices/INV-0001.pdf",
                            SaleDate = new DateTime(2024, 6, 10, 10, 30, 0, 0, DateTimeKind.Unspecified),
                            TotalAmount = 399.98m,
                            UserId = 3
                        },
                        new
                        {
                            SaleId = 2,
                            InvoicePath = "Invoices/INV-0002.pdf",
                            SaleDate = new DateTime(2024, 6, 11, 14, 15, 0, 0, DateTimeKind.Unspecified),
                            TotalAmount = 949.49m,
                            UserId = 3
                        },
                        new
                        {
                            SaleId = 3,
                            InvoicePath = "Invoices/INV-0003.pdf",
                            SaleDate = new DateTime(2024, 7, 3, 9, 0, 0, 0, DateTimeKind.Unspecified),
                            TotalAmount = 2499.00m,
                            UserId = 4
                        },
                        new
                        {
                            SaleId = 4,
                            InvoicePath = "Invoices/INV-0004.pdf",
                            SaleDate = new DateTime(2024, 8, 22, 16, 45, 0, 0, DateTimeKind.Unspecified),
                            TotalAmount = 1375.99m,
                            UserId = 4
                        },
                        new
                        {
                            SaleId = 5,
                            InvoicePath = "Invoices/INV-0005.pdf",
                            SaleDate = new DateTime(2024, 9, 5, 11, 0, 0, 0, DateTimeKind.Unspecified),
                            TotalAmount = 530.00m,
                            UserId = 3
                        },
                        new
                        {
                            SaleId = 6,
                            InvoicePath = "Invoices/INV-0006.pdf",
                            SaleDate = new DateTime(2024, 10, 1, 13, 30, 0, 0, DateTimeKind.Unspecified),
                            TotalAmount = 375.00m,
                            UserId = 4
                        });
                });

            modelBuilder.Entity("AetherAndIron.Models.SaleDetail", b =>
                {
                    b.Property<int>("DetailId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("DetailId"));

                    b.Property<int>("ProductId")
                        .HasColumnType("int");

                    b.Property<int>("Quantity")
                        .HasColumnType("int");

                    b.Property<int>("SaleId")
                        .HasColumnType("int");

                    b.Property<decimal>("Subtotal")
                        .HasColumnType("decimal(10,2)");

                    b.Property<decimal>("UnitPrice")
                        .HasColumnType("decimal(10,2)");

                    b.HasKey("DetailId");

                    b.HasIndex("ProductId");

                    b.HasIndex("SaleId");

                    b.ToTable("SaleDetails");

                    b.HasData(
                        new
                        {
                            DetailId = 1,
                            ProductId = 6,
                            Quantity = 2,
                            SaleId = 1,
                            Subtotal = 99.98m,
                            UnitPrice = 49.99m
                        },
                        new
                        {
                            DetailId = 2,
                            ProductId = 1,
                            Quantity = 1,
                            SaleId = 1,
                            Subtotal = 299.99m,
                            UnitPrice = 299.99m
                        },
                        new
                        {
                            DetailId = 3,
                            ProductId = 2,
                            Quantity = 1,
                            SaleId = 2,
                            Subtotal = 899.50m,
                            UnitPrice = 899.50m
                        },
                        new
                        {
                            DetailId = 4,
                            ProductId = 6,
                            Quantity = 1,
                            SaleId = 2,
                            Subtotal = 49.99m,
                            UnitPrice = 49.99m
                        },
                        new
                        {
                            DetailId = 5,
                            ProductId = 15,
                            Quantity = 1,
                            SaleId = 3,
                            Subtotal = 2499.00m,
                            UnitPrice = 2499.00m
                        },
                        new
                        {
                            DetailId = 6,
                            ProductId = 13,
                            Quantity = 1,
                            SaleId = 4,
                            Subtotal = 1200.00m,
                            UnitPrice = 1200.00m
                        },
                        new
                        {
                            DetailId = 7,
                            ProductId = 18,
                            Quantity = 7,
                            SaleId = 4,
                            Subtotal = 175.00m,
                            UnitPrice = 25.00m
                        },
                        new
                        {
                            DetailId = 8,
                            ProductId = 9,
                            Quantity = 1,
                            SaleId = 5,
                            Subtotal = 310.00m,
                            UnitPrice = 310.00m
                        },
                        new
                        {
                            DetailId = 9,
                            ProductId = 7,
                            Quantity = 1,
                            SaleId = 5,
                            Subtotal = 120.00m,
                            UnitPrice = 120.00m
                        },
                        new
                        {
                            DetailId = 10,
                            ProductId = 20,
                            Quantity = 2,
                            SaleId = 5,
                            Subtotal = 36.00m,
                            UnitPrice = 18.00m
                        },
                        new
                        {
                            DetailId = 11,
                            ProductId = 19,
                            Quantity = 1,
                            SaleId = 6,
                            Subtotal = 65.00m,
                            UnitPrice = 65.00m
                        },
                        new
                        {
                            DetailId = 12,
                            ProductId = 8,
                            Quantity = 3,
                            SaleId = 6,
                            Subtotal = 135.00m,
                            UnitPrice = 45.00m
                        },
                        new
                        {
                            DetailId = 13,
                            ProductId = 4,
                            Quantity = 1,
                            SaleId = 6,
                            Subtotal = 175.00m,
                            UnitPrice = 175.00m
                        });
                });

            modelBuilder.Entity("AetherAndIron.Models.User", b =>
                {
                    b.Property<int>("UserId")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("UserId"));

                    b.Property<int>("Age")
                        .HasColumnType("int");

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("FullName")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("Password")
                        .IsRequired()
                        .HasMaxLength(256)
                        .HasColumnType("nvarchar(256)");

                    b.Property<string>("PhoneNumber")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("Role")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<string>("Username")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.HasKey("UserId");

                    b.HasIndex("Username")
                        .IsUnique();

                    b.ToTable("Users");

                    b.HasData(
                        new
                        {
                            UserId = 1,
                            Age = 30,
                            CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            FullName = "Super Administrator",
                            Password = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9",
                            PhoneNumber = "03001234567",
                            Role = "SuperAdmin",
                            Username = "admin"
                        },
                        new
                        {
                            UserId = 2,
                            Age = 34,
                            CreatedAt = new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            FullName = "Victoria Hunt",
                            Password = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9",
                            PhoneNumber = "03011112233",
                            Role = "Admin",
                            Username = "victoria_hunt"
                        },
                        new
                        {
                            UserId = 3,
                            Age = 28,
                            CreatedAt = new DateTime(2024, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            FullName = "Edmund Brassworth",
                            Password = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9",
                            PhoneNumber = "03022223344",
                            Role = "Cashier",
                            Username = "edmund_brass"
                        },
                        new
                        {
                            UserId = 4,
                            Age = 25,
                            CreatedAt = new DateTime(2024, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            FullName = "Isolde Vane",
                            Password = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9",
                            PhoneNumber = "03033334455",
                            Role = "Cashier",
                            Username = "isolde_vane"
                        },
                        new
                        {
                            UserId = 5,
                            Age = 40,
                            CreatedAt = new DateTime(2024, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified),
                            FullName = "Percival Ashford",
                            Password = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9",
                            PhoneNumber = "03044445566",
                            Role = "Admin",
                            Username = "percival_ash"
                        });
                });

            modelBuilder.Entity("AetherAndIron.Models.Sale", b =>
                {
                    b.HasOne("AetherAndIron.Models.User", "User")
                        .WithMany("Sales")
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Restrict);

                    b.Navigation("User");
                });

            modelBuilder.Entity("AetherAndIron.Models.SaleDetail", b =>
                {
                    b.HasOne("AetherAndIron.Models.Product", "Product")
                        .WithMany("SaleDetails")
                        .HasForeignKey("ProductId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

                    b.HasOne("AetherAndIron.Models.Sale", "Sale")
                        .WithMany("SaleDetails")
                        .HasForeignKey("SaleId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                    b.Navigation("Product");

                    b.Navigation("Sale");
                });

            modelBuilder.Entity("AetherAndIron.Models.Product", b =>
                {
                    b.Navigation("SaleDetails");
                });

            modelBuilder.Entity("AetherAndIron.Models.Sale", b =>
                {
                    b.Navigation("SaleDetails");
                });

            modelBuilder.Entity("AetherAndIron.Models.User", b =>
                {
                    b.Navigation("Sales");
                });
#pragma warning restore 612, 618
        }
    }
}
