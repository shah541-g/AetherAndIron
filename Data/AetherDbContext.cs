using Microsoft.EntityFrameworkCore;
using AetherAndIron.Models;

namespace AetherAndIron.Data
{
    public class AetherDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleDetail> SaleDetails { get; set; }

        public AetherDbContext(DbContextOptions<AetherDbContext> options)
            : base(options) { }

        public AetherDbContext() { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Sale>()
                .HasOne(s => s.User)
                .WithMany(u => u.Sales)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SaleDetail>()
                .HasOne(sd => sd.Sale)
                .WithMany(s => s.SaleDetails)
                .HasForeignKey(sd => sd.SaleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SaleDetail>()
                .HasOne(sd => sd.Product)
                .WithMany(p => p.SaleDetails)
                .HasForeignKey(sd => sd.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<Sale>()
                .Property(s => s.TotalAmount)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<SaleDetail>()
                .Property(sd => sd.UnitPrice)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<SaleDetail>()
                .Property(sd => sd.Subtotal)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    Username = "admin",
                    Password = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9",
                    FullName = "Super Administrator",
                    Role = "SuperAdmin",
                    Age = 30,
                    PhoneNumber = "03001234567",
                    CreatedAt = new DateTime(2024, 1, 1)
                },
                new User
                {
                    UserId = 2,
                    Username = "victoria_hunt",
                    Password = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9",
                    FullName = "Victoria Hunt",
                    Role = "Admin",
                    Age = 34,
                    PhoneNumber = "03011112233",
                    CreatedAt = new DateTime(2024, 2, 10)
                },
                new User
                {
                    UserId = 3,
                    Username = "edmund_brass",
                    Password = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9",
                    FullName = "Edmund Brassworth",
                    Role = "Cashier",
                    Age = 28,
                    PhoneNumber = "03022223344",
                    CreatedAt = new DateTime(2024, 3, 5)
                },
                new User
                {
                    UserId = 4,
                    Username = "isolde_vane",
                    Password = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9",
                    FullName = "Isolde Vane",
                    Role = "Cashier",
                    Age = 25,
                    PhoneNumber = "03033334455",
                    CreatedAt = new DateTime(2024, 4, 20)
                },
                new User
                {
                    UserId = 5,
                    Username = "percival_ash",
                    Password = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9",
                    FullName = "Percival Ashford",
                    Role = "Admin",
                    Age = 40,
                    PhoneNumber = "03044445566",
                    CreatedAt = new DateTime(2024, 5, 15)
                }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = 1,
                    ItemName = "Chrono-Escapement Pocketwatch",
                    Category = "Clockwork",
                    Price = 299.99m,
                    StockQuantity = 10,
                    ArtifactPowerLevel = 7,
                    Condition = "Pristine"
                },
                new Product
                {
                    ProductId = 2,
                    ItemName = "Aetheric Levitation Core",
                    Category = "Clockwork",
                    Price = 899.50m,
                    StockQuantity = 4,
                    ArtifactPowerLevel = 9,
                    Condition = "Good"
                },
                new Product
                {
                    ProductId = 3,
                    ItemName = "Steam-Powered Gauntlet",
                    Category = "Clockwork",
                    Price = 449.99m,
                    StockQuantity = 8,
                    ArtifactPowerLevel = 6,
                    Condition = "Good"
                },
                new Product
                {
                    ProductId = 4,
                    ItemName = "Perpetual Motion Compass",
                    Category = "Clockwork",
                    Price = 175.00m,
                    StockQuantity = 15,
                    ArtifactPowerLevel = 5,
                    Condition = "Pristine"
                },
                new Product
                {
                    ProductId = 5,
                    ItemName = "Gear-Driven Navigation Sextant",
                    Category = "Clockwork",
                    Price = 320.00m,
                    StockQuantity = 6,
                    ArtifactPowerLevel = 6,
                    Condition = "Fair"
                },
                new Product
                {
                    ProductId = 6,
                    ItemName = "Aether Healing Potion",
                    Category = "Alchemical",
                    Price = 49.99m,
                    StockQuantity = 50,
                    ExpiryDate = new DateTime(2025, 12, 31),
                    Condition = "Good"
                },
                new Product
                {
                    ProductId = 7,
                    ItemName = "Transmutation Oil (Grade A)",
                    Category = "Alchemical",
                    Price = 120.00m,
                    StockQuantity = 15,
                    ExpiryDate = new DateTime(2025, 6, 15),
                    Condition = "Pristine"
                },
                new Product
                {
                    ProductId = 8,
                    ItemName = "Vial of Phosphorescent Elixir",
                    Category = "Alchemical",
                    Price = 45.00m,
                    StockQuantity = 30,
                    ExpiryDate = new DateTime(2025, 9, 1),
                    Condition = "Pristine"
                },
                new Product
                {
                    ProductId = 9,
                    ItemName = "Philosopher's Catalyst",
                    Category = "Alchemical",
                    Price = 310.00m,
                    StockQuantity = 7,
                    ExpiryDate = new DateTime(2025, 12, 31),
                    Condition = "Pristine"
                },
                new Product
                {
                    ProductId = 10,
                    ItemName = "Smelling Salts of Clarity",
                    Category = "Alchemical",
                    Price = 22.50m,
                    StockQuantity = 60,
                    ExpiryDate = new DateTime(2026, 3, 31),
                    Condition = "Good"
                },
                new Product
                {
                    ProductId = 11,
                    ItemName = "Ancient Iron Relic",
                    Category = "Relic",
                    Price = 599.99m,
                    StockQuantity = 5,
                    ArtifactPowerLevel = 9,
                    Condition = "Fair"
                },
                new Product
                {
                    ProductId = 12,
                    ItemName = "Ancient Cogsworth Relic",
                    Category = "Relic",
                    Price = 750.00m,
                    StockQuantity = 3,
                    ArtifactPowerLevel = 8,
                    Condition = "Worn"
                },
                new Product
                {
                    ProductId = 13,
                    ItemName = "Iron Golem Heart Crystal",
                    Category = "Relic",
                    Price = 1200.00m,
                    StockQuantity = 1,
                    ArtifactPowerLevel = 10,
                    Condition = "Fair"
                },
                new Product
                {
                    ProductId = 14,
                    ItemName = "Runed Boilerplate Fragment",
                    Category = "Relic",
                    Price = 430.00m,
                    StockQuantity = 4,
                    ArtifactPowerLevel = 7,
                    Condition = "Worn"
                },
                new Product
                {
                    ProductId = 15,
                    ItemName = "Brass Automaton Mk-III",
                    Category = "Automaton",
                    Price = 2499.00m,
                    StockQuantity = 2,
                    ArtifactPowerLevel = 10,
                    Condition = "Pristine"
                },
                new Product
                {
                    ProductId = 16,
                    ItemName = "Clockwork Courier Sparrow",
                    Category = "Automaton",
                    Price = 389.00m,
                    StockQuantity = 7,
                    ArtifactPowerLevel = 4,
                    Condition = "Good"
                },
                new Product
                {
                    ProductId = 17,
                    ItemName = "Steam Butler Unit (Refurbished)",
                    Category = "Automaton",
                    Price = 1150.00m,
                    StockQuantity = 3,
                    ArtifactPowerLevel = 6,
                    Condition = "Fair"
                },
                new Product
                {
                    ProductId = 18,
                    ItemName = "Gear & Sprocket Repair Kit",
                    Category = "Other",
                    Price = 25.00m,
                    StockQuantity = 50,
                    Condition = "Pristine"
                },
                new Product
                {
                    ProductId = 19,
                    ItemName = "Leather Carrying Satchel (Brass Clasps)",
                    Category = "Other",
                    Price = 65.00m,
                    StockQuantity = 20,
                    Condition = "Pristine"
                },
                new Product
                {
                    ProductId = 20,
                    ItemName = "Aether-Grade Lubricating Oil (1L)",
                    Category = "Other",
                    Price = 18.00m,
                    StockQuantity = 80,
                    Condition = "Good"
                }
            );

            modelBuilder.Entity<Sale>().HasData(
                new Sale
                {
                    SaleId = 1,
                    UserId = 3,
                    SaleDate = new DateTime(2024, 6, 10, 10, 30, 0),
                    TotalAmount = 399.98m,
                    InvoicePath = "Invoices/INV-0001.pdf"
                },
                new Sale
                {
                    SaleId = 2,
                    UserId = 3,
                    SaleDate = new DateTime(2024, 6, 11, 14, 15, 0),
                    TotalAmount = 949.49m,
                    InvoicePath = "Invoices/INV-0002.pdf"
                },
                new Sale
                {
                    SaleId = 3,
                    UserId = 4,
                    SaleDate = new DateTime(2024, 7, 3, 9, 0, 0),
                    TotalAmount = 2499.00m,
                    InvoicePath = "Invoices/INV-0003.pdf"
                },
                new Sale
                {
                    SaleId = 4,
                    UserId = 4,
                    SaleDate = new DateTime(2024, 8, 22, 16, 45, 0),
                    TotalAmount = 1375.99m,
                    InvoicePath = "Invoices/INV-0004.pdf"
                },
                new Sale
                {
                    SaleId = 5,
                    UserId = 3,
                    SaleDate = new DateTime(2024, 9, 5, 11, 0, 0),
                    TotalAmount = 530.00m,
                    InvoicePath = "Invoices/INV-0005.pdf"
                },
                new Sale
                {
                    SaleId = 6,
                    UserId = 4,
                    SaleDate = new DateTime(2024, 10, 1, 13, 30, 0),
                    TotalAmount = 375.00m,
                    InvoicePath = "Invoices/INV-0006.pdf"
                }
            );

            modelBuilder.Entity<SaleDetail>().HasData(
                new SaleDetail { DetailId = 1, SaleId = 1, ProductId = 6, Quantity = 2, UnitPrice = 49.99m, Subtotal = 99.98m },
                new SaleDetail { DetailId = 2, SaleId = 1, ProductId = 1, Quantity = 1, UnitPrice = 299.99m, Subtotal = 299.99m },
                new SaleDetail { DetailId = 3, SaleId = 2, ProductId = 2, Quantity = 1, UnitPrice = 899.50m, Subtotal = 899.50m },
                new SaleDetail { DetailId = 4, SaleId = 2, ProductId = 6, Quantity = 1, UnitPrice = 49.99m, Subtotal = 49.99m },
                new SaleDetail { DetailId = 5, SaleId = 3, ProductId = 15, Quantity = 1, UnitPrice = 2499.00m, Subtotal = 2499.00m },
                new SaleDetail { DetailId = 6, SaleId = 4, ProductId = 13, Quantity = 1, UnitPrice = 1200.00m, Subtotal = 1200.00m },
                new SaleDetail { DetailId = 7, SaleId = 4, ProductId = 18, Quantity = 7, UnitPrice = 25.00m, Subtotal = 175.00m },
                new SaleDetail { DetailId = 8, SaleId = 5, ProductId = 9, Quantity = 1, UnitPrice = 310.00m, Subtotal = 310.00m },
                new SaleDetail { DetailId = 9, SaleId = 5, ProductId = 7, Quantity = 1, UnitPrice = 120.00m, Subtotal = 120.00m },
                new SaleDetail { DetailId = 10, SaleId = 5, ProductId = 20, Quantity = 2, UnitPrice = 18.00m, Subtotal = 36.00m },
                new SaleDetail { DetailId = 11, SaleId = 6, ProductId = 19, Quantity = 1, UnitPrice = 65.00m, Subtotal = 65.00m },
                new SaleDetail { DetailId = 12, SaleId = 6, ProductId = 8, Quantity = 3, UnitPrice = 45.00m, Subtotal = 135.00m },
                new SaleDetail { DetailId = 13, SaleId = 6, ProductId = 4, Quantity = 1, UnitPrice = 175.00m, Subtotal = 175.00m }
            );
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=(localdb)\ProjectModels;Database=AetherAndIron;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}
