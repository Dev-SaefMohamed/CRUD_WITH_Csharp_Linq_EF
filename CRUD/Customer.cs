using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD
{
    // This is a Model class that represents an entity in your system.
    public class Customer
    {
        // coding by convention
        // EF automatically makes this a PK in Customer table
        // auto incrementing
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public double Budget { get; set; } = 0;

        public override string ToString()
        {
            return $"{CustomerName} has a budget of {Budget:C}\n";
        }
    
    }
}
// Customer = defines the shape of the data (a single row in the table).
// This class maps to a Customers table in the database. 