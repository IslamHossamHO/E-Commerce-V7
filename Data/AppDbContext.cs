using Microsoft.EntityFrameworkCore;
using E_Commerce.Models;

namespace E_Commerce.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerProfile> CustomerProfiles { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>()
                .HasOne(c => c.CustomerProfile)
                .WithOne(cp => cp.Customer)
                .HasForeignKey<CustomerProfile>(cp => cp.CustomerID);

            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Orders)
                .WithOne(o => o.Customer) 
                .HasForeignKey(o => o.CustomerID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Category>()
                .HasMany(c => c.Products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryID);

            modelBuilder.Entity<Product>()
                .HasMany(p => p.Orders)
                .WithMany(o => o.Products);


            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, Name = "Islam Hossam", Email = "islam@example.com", Phone = "1234567890", Password = "pass123", ConfirmPassword = "pass123" },
                new Customer { Id = 2, Name = "Mohamed Islam", Email = "mi@example.com", Phone = "0987654321", Password = "pass456", ConfirmPassword = "pass456" },
                new Customer { Id = 3, Name = "Zeyad", Email = "zeyad@example.com", Phone = "111222333", Password = "pass789", ConfirmPassword = "pass789" },
                new Customer { Id = 4, Name = "Om Ali", Email = "omali@example.com", Phone = "444555666", Password = "pass000", ConfirmPassword = "pass000" },
                new Customer { Id = 5, Name = "Ritaj", Email = "rita@example.com", Phone = "777888999", Password = "pass321", ConfirmPassword = "pass321" }
            );

            modelBuilder.Entity<CustomerProfile>().HasData(
                new CustomerProfile { Id = 1, Adress = "123 Main St", CustomerID = 1 },
                new CustomerProfile { Id = 2, Adress = "456 Oak Ave", CustomerID = 2 },
                new CustomerProfile { Id = 3, Adress = "789 Pine Rd", CustomerID = 3 },
                new CustomerProfile { Id = 4, Adress = "101 Maple Dr", CustomerID = 4 },
                new CustomerProfile { Id = 5, Adress = "202 Elm St", CustomerID = 5 }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics", Description = "Electronic devices" },
                new Category { Id = 2, Name = "Clothing", Description = "Apparel and fashion" },
                new Category { Id = 3, Name = "Home", Description = "Home appliances" },
                new Category { Id = 4, Name = "Books", Description = "Books and literature" },
                new Category { Id = 5, Name = "Sports", Description = "Sports equipment" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Laptop", Description = "Gaming Laptop", CategoryID = 1 , Price = 250.0 , Quantity = 5},
                new Product {Id = 2, Name = "Smartphone", Description = "Latest Model", CategoryID = 1, Price = 250.0, Quantity = 2 },
                new Product {Id = 3, Name = "T-Shirt", Description = "Cotton Shirt", CategoryID = 2, Price = 250.0, Quantity = 100 },
                new Product {Id = 4, Name = "Microwave", Description = "800W Microwave", CategoryID = 3, Price = 1000.0, Quantity = 3 },
                new Product {Id = 5, Name = "Football", Description = "Official size football", CategoryID = 5, Price = 100.0, Quantity = 0 }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order { Id = 1, Date = new DateTime(2025, 01, 01), TotalPrice = 1500, CustomerID = 1 },
                new Order { Id = 2, Date = new DateTime(2025, 01, 05), TotalPrice = 500, CustomerID = 2 },
                new Order { Id = 3, Date = new DateTime(2025, 01, 10), TotalPrice = 200, CustomerID = 3 },
                new Order { Id = 4, Date = new DateTime(2025, 01, 15), TotalPrice = 1000, CustomerID = 4 },
                new Order { Id = 5, Date = new DateTime(2025, 01, 20), TotalPrice = 750, CustomerID = 5 }
            );
        }
    }
}
