using StockKeeper;

StockService stockService = new StockService();
stockService.AddItem("ART001", "Sample Item", Category.Other, 19.99m, 100, 10);
stockService.AddItem("ART002", "Another Item", Category.Component, 29.99m, 50, 5);
stockService.AddItem("ART003", "Third Item", Category.Storage, 9.99m, 200, 20);
stockService.AddItem("ART001", "Fourth Item", Category.Network, 49.99m, 30, 3);
