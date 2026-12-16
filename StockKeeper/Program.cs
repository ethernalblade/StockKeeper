using StockKeeper;
using System.Xml.Linq;

StockService stockService = new StockService();

stockService.AddItem("ART001", "Sample Item", Category.Other, 19.99m, 100, 10);
stockService.AddItem("ART002", "Another Item", Category.Other, 29.99m, 50, 5);
stockService.AddItem("ART003", "Third Item", Category.Storage, 9.99m, 200, 20);
stockService.AddItem("ART004", "Secret Item", Category.Storage, 5.49m, 500, 1);
stockService.AddItem("ART005", "Fabulous Item", Category.Storage, 2.19m, 70, 6);
stockService.AddItem("ART006", "Legendery Item", Category.Network, 6.29m, 300, 2);

string joined = string.Join(", ", Enum.GetNames(typeof(Category)));
bool running = true;
while (running)
{
    DrawMainMenu();
    int answer = ReadInt("Enter a number: ");
    try
    {
        switch (answer)
        {
            
            case 0:
                running = false;
                break;
            case 1:
                AddItemMenu(stockService, joined);
                break;
            case 3:
                RemoveItemMenu(stockService);
                break;
            case 4:
                StockMenu(stockService, "in");
                break;
            case 5:
                StockMenu(stockService, "out");
                break;
            case 6:
                FindByArticleMenu(stockService);
                break;
            case 7:
                SearchByNameMenu(stockService);
                break;
            case 8:
                FilterByCategoryMenu(stockService, joined);
                break;
            case 9:
                ShowAllItemsMenu(stockService);
                break;
            case 10:
                ReportsMenu(stockService);
                break;


            default: Console.WriteLine("Unknown option"); break;

        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
    }
}



static void DrawMainMenu()
{
    Console.WriteLine("=== StockKeeper ===");
    Console.WriteLine("1. Add item");
    Console.WriteLine("2. Change item");
    Console.WriteLine("3. Delete item");
    Console.WriteLine("4. Stock in");
    Console.WriteLine("5. Stock out");
    Console.WriteLine("6. Find by article");
    Console.WriteLine("7. Search by name");
    Console.WriteLine("8. Show items by category");
    Console.WriteLine("9. Show all items");
    Console.WriteLine("10. Reports");
    Console.WriteLine("0. Exit");
}

static void DrawReportsMenu()
{
    Console.WriteLine("=== ReportsMenu ===");
    Console.WriteLine("1. Total stock cost");
    Console.WriteLine("2. Low stock items");
    Console.WriteLine("3. Count by category");
    Console.WriteLine("0. Back");

}
static int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int value))
        {
            return value;
        }
        Console.WriteLine("Please enter a valid number.");
    }
}
static string ReadNonEmptyString(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input))
        {
            return input;
        }
        Console.WriteLine("Please enter a valid article/name.");
    }
}
static Category ReadCategory(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (Enum.TryParse<Category>(input, ignoreCase: true, out Category value)
            && Enum.IsDefined(typeof(Category), value))
        { 
            return value;
        }
        Console.WriteLine("Please enter a valid category.");
    }
}
static decimal ReadDecimal(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (decimal.TryParse(input, out decimal value))
        {
            return value;
        }
        Console.WriteLine("Please enter a valid price value.");
    }
}
static void AddItemMenu(StockService service, string joined){
    string article = ReadNonEmptyString("Enter new item Article: ");
    string name = ReadNonEmptyString("Enter new item Name: ");
    Category category = ReadCategory($"{joined}\nEnter new item Category: ");
    decimal price = ReadDecimal("Enter new item price: ");
    int amount = ReadInt("Enter new item amount: ");
    int minimumAmount = ReadInt("Enter new item minimum amount: ");
    service.AddItem(article, name, category, price, amount, minimumAmount);
    Console.WriteLine("Item added successfully!");
}

static void PrintItems(IEnumerable<Item> items)
{
    if(!items.Any())
    {
        Console.WriteLine("No items");
        return;
    }
    foreach(var i in items)
    {
        Console.WriteLine($"{i.Article} | {i.Name} | {i.Category} | {i.Price} EUR | qty: {i.Amount} | MA: {i.MinimumAmount} |");
    }

}
static void ShowAllItemsMenu(StockService service)
{
    var allItems = service.GetAllItems();
    PrintItems(allItems);
}

static void StockMenu(StockService service, string act)
{
    Item? result;
    string article = ReadNonEmptyString("Enter item Article: ");
    if (act == "in")
    {
        int amount = ReadInt("Enter amount to add:");
        result = service.StockIn(article, amount);
    }
    else 
    {
        int amount = ReadInt("Enter amount to remove:");
        result = service.StockOut(article, amount);
    }
    if (result == null)
    {
        Console.WriteLine("Item not found");
        return;
    }
    Console.WriteLine($"Item ART:{result.Article} stocked {act} successfully! Current amount: {result.Amount}");
}
static void RemoveItemMenu(StockService service)
{
    string article = ReadNonEmptyString("Enter item Article: ");
    var result = service.RemoveItem(article);
    if(result == null)
    {
        Console.WriteLine("Item not found");
        return;
    }
    Console.WriteLine($"Item ART:{result.Article} removed successfully!");
}
static void FindByArticleMenu(StockService service)
{
    string article = ReadNonEmptyString("Enter item Article: ");
    var result = service.FindByArticle(article);
    if (result == null)
    {
        Console.WriteLine("Item not found");
        return;
    }
    PrintItems([result]);
}
static void SearchByNameMenu(StockService service)
{
    string name = ReadNonEmptyString("Enter item Name: ");
    var result = service.SearchByName(name);
    PrintItems(result);
}
static void FilterByCategoryMenu(StockService service, string joined)
{
    Category category = ReadCategory($"{joined}\nEnter items Category: ");
    var result = service.FilterByCategory(category);
    PrintItems(result);
}
static void ReportsMenu(StockService service)
{
    while (true)
    {
        DrawReportsMenu();
        int answer = ReadInt("Enter a number: ");
        switch (answer)
        {
            case 0:
                return;
            case 1:
                Console.WriteLine($"Total items cost: {service.TotalItemsCost()} EUR");
                break;
            case 2:
                var lowstock = service.LowStockItems();
                PrintItems(lowstock);
                break;
            case 3:
                var counts = service.CountByCategory();
                if(counts.Count == 0)
                {
                    Console.WriteLine("No items");
                    break;
                }
                foreach (var pair in counts)
                {
                    Console.WriteLine($"{pair.Key}: {pair.Value}");
                }
                break;
            default:
                Console.WriteLine("Unknown option"); 
                break;
        }
    }
}


//Console.WriteLine("=== ReportsMenu ===");
//Console.WriteLine("1. Total stock cost");
//Console.WriteLine("2. Low stock items");
//Console.WriteLine("3. Count by category");
//Console.WriteLine("0. Back");