using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD
{
    // The Context is a class that inherits from DbContext in Entity Framework.
    // [Its role is]:
    // -> To act as a bridge between your C# classes (like Customer) and the database.
    // -> To tell EF Core that you want a table for Customers.
   
    internal class CustomerContext : DbContext
    {
        // -> : Add DbSet properties for each model
        // - Each DbSet represents a table in the database
        // - Example: DbSet<Customer> Customers → will create a "Customers" table
        public DbSet<Customer> Customers { get; set; }

        // -> : Connection string configuration

        // - [Best practice]: store the connection string in appsettings.json 
        //   and configure it in Program.cs (cleaner & more secure).

        //Ex: Best practice_

        //1-) appsettings.json
        // "ConnectionStrings": {
        // "DefaultConnection": "Server=.;Database=MyAppDb;Trusted_Connection=True;TrustServerCertificate=True;"
        //}

        //2-) CustomerContext.cs
        //public class CustomerContext : DbContext
        //{
        //    public CustomerContext(DbContextOptions<CustomerContext> options)
        //        : base(options) { }

        //    public DbSet<Customer> Customers { get; set; }
        //}

        //3-) Program.cs
        //builder.Services.AddDbContext<CustomerContext>(options =>
            //options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


        // - [Alternative]: override OnConfiguring inside the DbContext 
        //   and put the connection string directly (useful for testing/small apps).

        // [OnConfiguring] tells EF Core how to connect to the database.

        //This works fine for small/test projects.
        //Downside: connection string is hardcoded
        //→ not secure or flexible.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // [UseSqlServer("")] sets SQL Server as the provider and uses the given connection string.
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=RankenCustomers;Trusted_Connection=True;MultipleActiveResultSets=true"); // Connection string goes here
        }

        // give my app some seed data
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
              modelBuilder.Entity<Customer>().HasData(
                  new Customer { CustomerId = 1, CustomerName = "Alice", Budget = 1000 },
                  new Customer { CustomerId = 2, CustomerName = "john", Budget = 35000 },
                  new Customer { CustomerId = 3, CustomerName = "scarlett", Budget = 5000 }
              );
        }
    }
}
// CustomerContext = manages the connection to the database and provides access to the Customers table.