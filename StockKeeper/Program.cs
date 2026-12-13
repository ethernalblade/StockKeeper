using StockKeeper;

StockService stockService = new StockService();
stockService.AddItem("ART001", "Sample Item", Category.Other, 19.99m, 100, 10);
stockService.AddItem("ART002", "Another Item", Category.Other, 29.99m, 50, 5);
stockService.AddItem("ART003", "Third Item", Category.Storage, 9.99m, 200, 20);
stockService.AddItem("ART004", "Secret Item", Category.Storage, 5.49m, 500, 1);
stockService.AddItem("ART005", "Fabulous Item", Category.Storage, 2.19m, 70, 6);
stockService.AddItem("ART006", "Legendery Item", Category.Network, 6.29m, 300, 2);

var categoryCount = stockService.CountByCategory();
foreach(var category in categoryCount)
{
    Console.WriteLine($"Category {category.Key}: {category.Value}");
}