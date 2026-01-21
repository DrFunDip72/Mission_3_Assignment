using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace Mission_3_Assignment
{
    // FoodItem class to represent a food item in the inventory
    internal class FoodItem
    {

        // Declaring the variables public so they can be accessed outside the class
        public string Name { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public DateTime ExpirationDate { get; set; }

        // Constructor to initialize a FoodItem object
        public FoodItem(string name, string category, int quantity, DateTime expirationDate) { 
        
            Name = name;
            Category = category;
            Quantity = quantity;
            ExpirationDate = expirationDate;

        }

        // Static method to get user input and create a new FoodItem object
        public static FoodItem GetFoodFromUser()
        {
            // Name
            string name;
            while (true)
            {
                Console.Write("Enter the Name: ");
                name = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(name)) break;
                Console.WriteLine("Name cannot be empty. Please try again.");
            }

            // Category
            string category;
            while (true)
            {
                Console.Write("Select the Category: ");
                category = Console.ReadLine() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(category)) break;
                Console.WriteLine("Category cannot be empty. Please try again.");
            }

            // Quantity
            int quantity;
            while (true)
            {
                Console.Write("Enter the Quantity: ");
                string qtyInput = Console.ReadLine() ?? string.Empty;
                if (int.TryParse(qtyInput, out quantity) && quantity >= 0)
                {
                    break;
                }
                Console.WriteLine("Invalid quantity. Enter a whole number >= 0.");
            }

            // Expiration Date (accept common MM/DD/YYYY formats)
            DateTime expirationDate;
            string[] acceptedFormats = { "MM/dd/yyyy", "M/d/yyyy", "MM/d/yyyy", "M/dd/yyyy" };
            while (true)
            {
                Console.Write("Enter the Expiration Date (MM/DD/YYYY): ");
                string dateInput = Console.ReadLine() ?? string.Empty;
                if (DateTime.TryParseExact(dateInput, acceptedFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out expirationDate))
                {
                    expirationDate = expirationDate.Date;
                    break;
                }
                Console.WriteLine("Invalid date format. Please use MM/DD/YYYY (example: 09/30/2026).");
            }

            return new FoodItem(name.Trim(), category.Trim(), quantity, expirationDate);
        }

    }
}
