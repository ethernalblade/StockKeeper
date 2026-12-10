# StockKeeper

A small console application for warehouse stock management, written in C# (.NET).
Add items, record stock coming in and going out, search and sort, and see simple reports.

> **Status:** work in progress. The checkboxes in the Roadmap show what is already done.

## Features

- Add, edit and delete items (article, name, category, price, amount, minimum amount)
- Stock in and stock out
- Find an item by article or by part of its name, filter by category, sort by name, price or amount
- Reports: total value of the warehouse, items at or below their minimum amount, number of items per category
- Data is saved between runs (JSON first, then SQLite behind the same interface)

## Behavior

- An item is reported as low stock when its amount is **less than or equal to** its minimum amount.
- If an article does not exist, the program shows a "not found" message. Invalid actions (a negative number, taking out more than is in stock, a duplicate article) show an error message and change nothing.
- Every change is saved right away. If saving fails, the data is reloaded from the storage and an error is shown, so the program and the storage never disagree.

## How to run

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download) or newer.

```
git clone https://github.com/ethernalblade/StockKeeper.git
cd StockKeeper
dotnet run --project StockKeeper
```

## Project structure

```
StockKeeper/
├── StockKeeper.slnx
├── README.md
├── StockKeeper/
│   ├── Program.cs         menu and user input, shows results and error messages
│   ├── StockService.cs    all warehouse logic, no console calls
│   ├── Item.cs            an item and the rules it protects
│   ├── Category.cs        item categories
│   ├── SortField.cs, SortOrder.cs
│   ├── IStorage.cs        load / save contract
│   ├── JsonStorage.cs
│   └── SqliteStorage.cs
└── StockKeeper.Tests/
```

Files for later versions are added to the repository as they are written.

## Roadmap

- [ ] v1: warehouse in memory (items, service, reports, menu)
- [ ] v2: JSON storage behind `IStorage`
- [ ] v3: SQLite storage, switching between JSON and SQLite without changing the service
- [ ] v4: unit tests, final README, `v1.0` release

## Known limitations

- The whole list is saved after every operation, not a single record.
- Console interface only: no colors, no tables.
- One warehouse and one user.

## About

Learning project, my second one after [GridDungeon](https://github.com/ethernalblade/GridDungeon).
