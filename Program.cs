using Mission_3_Assignment;
using System.Reflection.Metadata.Ecma335;
using System.Xml.Linq;

internal class Program
{
    private static void Main(string[] args)
    {
        List<FoodItem> inventory = new List<FoodItem>(); // Creates a list "inventory" that will contain all FoodItems

        while (true)
        {
            PrintMenu();
            int selection = ReadMenuSelection();

            Console.WriteLine();

            if (selection == 1)
            {
                Console.WriteLine("Please enter the following information:");
                FoodItem newFood = FoodItem.GetFoodFromUser(); // Gets user input for food item and creates that new object
                inventory.Add(newFood); // Add FoodItem to the inventory
            }
            else if (selection == 2)
            {
                DeleteFoodItem(inventory);
            }
            else if (selection == 3)
            {
                PrintInventory(inventory);
            }
            else if (selection == 4)
            {
                Console.WriteLine();
                Console.WriteLine("Exitting the program.");
                Console.WriteLine("Have a nice day!");
                break;
            }

            Console.WriteLine();
        }

        // PrintMenu method to display the menu options
        static void PrintMenu()
        {
            Console.WriteLine("Welcome to the Food Inventory System!");
            Console.WriteLine("Please select an option between 1-4:");
            Console.WriteLine("1. Add Food Item");
            Console.WriteLine("2. Delete Food Item");
            Console.WriteLine("3. Print Food Items");
            Console.WriteLine("4. Exit");
        }
        
        // Read the user's menu selection and re-prompt until valid
        static int ReadMenuSelection()
        {
            while (true)
            {
                Console.Write("Selection: ");
                string input = Console.ReadLine() ?? string.Empty;
                if (int.TryParse(input.Trim(), out int selection) && selection >= 1 && selection <= 4)
                {
                    return selection;
                }
                Console.WriteLine("Invalid selection. Please enter a number between 1 and 4.");
            }
        }
        
        // Method to delete a FoodItem
        static void DeleteFoodItem(List<FoodItem> inventory)
        {
            if (inventory == null) throw new ArgumentNullException(nameof(inventory));

            if (inventory.Count == 0)
            {
                Console.WriteLine("The inventory is empty. There is nothing to delete.");
                return;
            }

            Console.WriteLine("Displaying all Food Items in the inventory:");

            for (int i = 0; i < inventory.Count; i++)
            {
                FoodItem item = inventory[i];
                Console.WriteLine($"{i + 1}. {item.Name} - {item.Category} - {item.Quantity} - {item.ExpirationDate.ToString("MM/dd/yyyy")}");
            }

            while (true)
            {
                Console.Write($"Enter the number of the item you wish to delete (1-{inventory.Count}) or 0 to cancel: ");
                string input = Console.ReadLine() ?? string.Empty;
                if (!int.TryParse(input.Trim(), out int userDelete))
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                    continue;
                }

                if (userDelete == 0)
                {
                    Console.WriteLine("Delete cancelled.");
                    return;
                }

                if (userDelete < 1 || userDelete > inventory.Count)
                {
                    Console.WriteLine($"Invalid selection. Please enter a number between 1 and {inventory.Count}.");
                    continue;
                }

                inventory.RemoveAt(userDelete - 1); // Deletes the FoodItem from the inventory
                Console.WriteLine("Item deleted.");
                return;
            }

        }

        // Method to Print all FoodItems in the inventory
        static void PrintInventory(List<FoodItem> inventory)
        {
            if (inventory == null) throw new ArgumentNullException(nameof(inventory));

            if (inventory.Count == 0)
            {
                Console.WriteLine("Inventory is empty.");
                return;
            }

            Console.WriteLine("Printing the list of Current Food Items (Name - Category - Quantity - Exp. Date) : ");
            foreach (FoodItem item in inventory)
            {
                Console.WriteLine(item.Name + " - " + item.Category + " - " + item.Quantity + " - " + item.ExpirationDate.ToString("MM/dd/yyyy"));
            }
        }

    }

}
