namespace InventoryTracker;
using System.Text.Json;
using System.IO;

class Program
{
    // Products below this quantity are flagged as low stock.
    private const int LowStockThreshold = 5;

    static void Main(string[] args)
    {
        Console.WriteLine("==============================");
        Console.WriteLine("     STOCK INVENTORY TRACKER");
        Console.WriteLine("==============================");

        Console.WriteLine();

        Console.WriteLine("Welcome to the Stock Inventory Tracker!");
        Console.WriteLine("Manage your products and stock levels here.");

        Console.WriteLine();
        
        // Restore the saved inventory when possible; start empty if no valid file exists.
        List<Product> inventory;
        if (File.Exists("inventory.json"))
        {
            try
            {
                string json = File.ReadAllText("inventory.json");
                inventory = JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>(); 
            }
            catch (JsonException)
            {
                // Ignore malformed saved data and let the user continue with an empty inventory.
                Console.WriteLine("Error reading inventory file. Starting with an empty inventory.");
                inventory = new List<Product>();
            }
        }
        else
        {
            inventory = new List<Product>();
        }

        bool running = true;

        while (running)
        {
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. View Inventory");
            Console.WriteLine("3. Update Stock");
            Console.WriteLine("4. Remove Product");
            Console.WriteLine("5. Search Products");
            Console.WriteLine("6. Sort Inventory");
            Console.WriteLine("7. Inventory Value Report ");
            Console.WriteLine("8. Exit");

            Console.WriteLine();
            Console.WriteLine("Please select an option:");

            string choice = Console.ReadLine();

            Console.WriteLine("You selected option: " + choice);

            if (choice == "1")
            {
                AddProduct(inventory);
            }
            
            else if (choice == "2")
            {
                ViewInventory(inventory);
            }
            
            else if (choice == "3")
            {
                UpdateStock(inventory);
            }
            
            else if (choice == "4")
            {
                RemoveProduct(inventory);
            }

            else if (choice == "5")
            {
                SearchProducts(inventory);
            }

            else if (choice == "6")
            {
                SortInventory(inventory);
            }

            else if (choice == "7")
            {
                InventoryValueReport(inventory);
            }

            else if (choice == "8")
            {
                Console.WriteLine("Thank you for using the Stock Inventory Tracker!");
                running = false;
            }
            
            else
            {
                Console.WriteLine("Invalid option selected. Please try again.");
            }
            
            Console.WriteLine();
        }
        
        Console.WriteLine();
    }
    
    public static void AddProduct(List<Product> inventory)
    {
        Console.WriteLine("You chose to add a product.");

        string name;
        while (true)
        {
            Console.WriteLine("Enter product name:");
            name = Console.ReadLine().Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Product name cannot be empty. Please try again.");
                continue;
            }

            // Treat names as duplicates even when their capitalization differs.
            if (inventory.Any(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Product already exists in inventory. Please try again.");
                continue;
            }

            break;
        }

        Console.WriteLine("Enter product price:");
        decimal price;
        while (!decimal.TryParse(Console.ReadLine(), out price) || price <= 0)
        {
            Console.WriteLine("Invalid product price, enter a positive number.");
        }

        Console.WriteLine("Enter product quantity:");
        int quantity;
        while (!int.TryParse(Console.ReadLine(), out quantity) || quantity < 0)
        {
            Console.WriteLine("Invalid product quantity, enter a non-negative integer.");
        }

        Product newProduct = new Product
        {
            Name = name,
            Price = price,
            Quantity = quantity
        };
        inventory.Add(newProduct);
        Console.WriteLine("Product added successfully!");
        SaveInventory(inventory);
    }

    public static void ViewInventory(List<Product> inventory)
    {
        Console.WriteLine("You chose to view the inventory.");
        Console.WriteLine("==========================================" +
                          "\n             CURRENT INVENTORY" +
                          "\n==========================================");
        if (inventory.Count == 0)
        {
            Console.WriteLine("Your inventory is currently empty.");
        }
        else
        {
            Console.WriteLine("Products in Inventory:");
            foreach (Product p in inventory)
            {
                Console.WriteLine($"Name: {p.Name} \nPrice: £{p.Price:F2} \nQuantity: {p.Quantity}");
                if (p.Quantity < LowStockThreshold)
                {
                    Console.WriteLine("Warning: Low stock!");
                }
                Console.WriteLine("------------------------------------------");
            }
            Console.WriteLine("Total number of products in inventory: " + inventory.Count);
            Console.WriteLine("Total units in stock: " + inventory.Sum(p => p.Quantity));
            
            // List low-stock product names separately from the per-product warnings above.
            var lowStockProducts = inventory.Where(p => p.Quantity < LowStockThreshold).ToList();

            if (lowStockProducts.Count > 0)
            {
                Console.WriteLine($"Products with less than {LowStockThreshold} in stock:");   
                foreach (Product product in lowStockProducts)
                {
                    Console.WriteLine(product.Name);
                }
            }
            else
            {
                Console.WriteLine($"No products have less than {LowStockThreshold} in stock.");
            }
            
            Console.WriteLine("Total inventory value: £" + inventory.Sum(p => p.Price * p.Quantity).ToString("F2") + "\n");
            Console.WriteLine("==========================================");
        }
    }

    public static void UpdateStock(List<Product> inventory)
    {
        Console.WriteLine("You chose to update stock.");
        if (inventory.Count == 0)
        {
            Console.WriteLine("Your inventory is currently empty. No products to update.");
        }
        else
        {
            Console.WriteLine("Enter product name:");
                
            string productName = Console.ReadLine().Trim();
            Product product = inventory.FirstOrDefault(p =>
                string.Equals(p.Name, productName, StringComparison.OrdinalIgnoreCase));
            if (product == null)
            {
                Console.WriteLine("Product not found in inventory.");
            }
            else
            {
                Console.WriteLine($"Current stock for {product.Name}: {product.Quantity}");
                Console.WriteLine("Enter new stock quantity:");
                int newQuantity;
                while (!int.TryParse(Console.ReadLine(), out newQuantity) || newQuantity < 0)
                {
                    Console.WriteLine("Invalid product quantity, enter a non-negative integer.");
                }

                product.Quantity = newQuantity;
                Console.WriteLine("Stock updated successfully!");
                SaveInventory(inventory);
            }
        }
    }

    public static void RemoveProduct(List<Product> inventory)
    {
        Console.WriteLine("You chose to remove a product.");
        if (inventory.Count == 0)
        {
            Console.WriteLine("Your inventory is currently empty. No products to remove.");
        }
        else
        {
            Console.WriteLine("Enter product name:");

            string productName = Console.ReadLine().Trim();
            Product product = inventory.FirstOrDefault(p =>
                string.Equals(p.Name, productName, StringComparison.OrdinalIgnoreCase));
            if (product == null)
            {
                Console.WriteLine("Product not found in inventory.");
            }
            else
            {
                inventory.Remove(product);
                Console.WriteLine("Product removed successfully!");
                SaveInventory(inventory);
            }
        }
    }

    public static void SearchProducts(List<Product> inventory)
    {
        Console.WriteLine("You chose to search for products. Please enter a search term:");
        string searchTerm = Console.ReadLine().Trim();
        var products = inventory.Where(p => p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            Console.WriteLine("Search term cannot be empty. Please try again.");
        }    
        else if (!products.Any())
        {
            Console.WriteLine("Product not found.");
        }
        else
        {
            foreach (var product in products)
            {
                Console.WriteLine($"Product found: {product.Name}, Price: £{product.Price:F2}, Stock: {product.Quantity}");
            }
        }
    }

    public static void SortInventory(List<Product> inventory)
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("Your inventory is currently empty. No products to sort.");
            return;
        }
        
        string sortAgain;

        // Keep showing the sort menu until a valid sort option is selected.
        do
        {
            IEnumerable<Product> sortedInventory;
            string sortDescription;
            while (true)
            {
                Console.WriteLine("You chose to sort the inventory. Please select a sorting option:");
                Console.WriteLine("1. Sort by Name (A-Z)");
                Console.WriteLine("2. Sort by Name (Z-A)");
                Console.WriteLine("3. Sort by Price (Low to High)");
                Console.WriteLine("4. Sort by Price (High to Low)");

                string choice = Console.ReadLine();
                Console.WriteLine("You selected option: " + choice);

                switch (choice)
                {
                    case "1":
                        sortedInventory = inventory.OrderBy(p => p.Name);
                        sortDescription = "Name (A-Z)";
                        break;
                    case "2":
                        sortedInventory = inventory.OrderByDescending(p => p.Name);
                        sortDescription = "Name (Z-A)";
                        break;
                    case "3":
                        sortedInventory = inventory.OrderBy(p => p.Price);
                        sortDescription = "Price (Low to High)";
                        break;
                    case "4":
                        sortedInventory = inventory.OrderByDescending(p => p.Price);
                        sortDescription = "Price (High to Low)";
                        break;
                    default:
                        Console.WriteLine("Invalid option selected. Please try again.");
                        Console.WriteLine();
                        // Continue the inner loop to ask for a sort option again.
                        continue;
                }

                break;
            }

            Console.WriteLine($"Sorting inventory by {sortDescription}...");
            foreach (Product product in sortedInventory)
            {
                Console.WriteLine($"Name: {product.Name}, Price: £{product.Price:F2}, Stock: {product.Quantity}");
            }

            do
            {
                Console.WriteLine("Would you like to sort the inventory again? (y/n)");
                sortAgain = Console.ReadLine().Trim().ToLower();
                if (!string.Equals(sortAgain, "y") &&
                    !string.Equals(sortAgain, "n"))
                {
                    Console.WriteLine("Invalid response. Please enter y or n.");
                }
            }
            while (!string.Equals(sortAgain, "y") &&
                   !string.Equals(sortAgain, "n"));
        }
        while (string.Equals(sortAgain, "y"));
    }
    
    public static void InventoryValueReport(List<Product> inventory)
    {
        Console.WriteLine("You chose to generate an inventory value report.");
        if (inventory.Count == 0)
        {
            Console.WriteLine("Your inventory is currently empty. No products to report.");
            return;
        }

        decimal totalInventoryValue = inventory.Sum(p => p.Price * p.Quantity);
        Console.WriteLine($"Total inventory value: £{totalInventoryValue:F2}");
        
        Console.WriteLine();
        
        Console.WriteLine("Individual product values in descending order:");
        foreach (Product product in inventory.OrderByDescending(p => p.Price * p.Quantity))
        {
            Console.WriteLine($"Name: {product.Name}, Value: £{product.Price * product.Quantity:F2}");
        }

        Console.WriteLine();
        
        Console.WriteLine("Individual product quantities in descending order:");
        foreach (Product product in inventory.OrderByDescending(p => p.Quantity))
        {
            Console.WriteLine($"Name: {product.Name}, Quantity: {product.Quantity}");
        }
        
        Console.WriteLine();
    }
    
    // Write the current inventory as readable JSON so it can be loaded on the next run.
    public static void SaveInventory(List<Product> inventory)
    {
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string json = JsonSerializer.Serialize(inventory, options);
        File.WriteAllText("inventory.json", json);
    }
}