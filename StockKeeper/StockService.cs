namespace StockKeeper
{
    class StockService
    {
        private readonly Dictionary<string, Item> _items = new(StringComparer.OrdinalIgnoreCase);
        public Item AddItem(string article, string name, Category category, decimal price, int amount, int minimumAmount)
        {
            Item item = new Item(article, name, category, price, amount, minimumAmount);
            if (_items.ContainsKey(item.Article))
            {
                throw new InvalidOperationException($"Article {item.Article} already exists");
            }
            _items[item.Article] = item;
            return item;
        }
        public Item? RemoveItem(string article)
        {
            Item? item = FindByArticle(article);
            if (item == null)
            {
                return null;
            }
            _items.Remove(item.Article);
            return item;            
        }
        public Item? UpdateItem(string article, string? name = null, Category? category = null,
                        decimal? price = null, int? minimumAmount = null)
        {
            Item? item = FindByArticle(article);
            if (item == null)
            {
                return null;
            }

            Item updated = new Item(item.Article, name ?? item.Name, category ?? item.Category,
                                    price ?? item.Price, item.Amount, minimumAmount ?? item.MinimumAmount);
            _items[item.Article] = updated;
            return updated;
        }
        public Item? StockIn(string article, int amount)
        {
            Item? item = FindByArticle(article);
            if (item == null)
            {
                return null;
            }
            item.StockIn(amount);
            return item;
        }
        public Item? StockOut(string article, int amount)
        {
            Item? item = FindByArticle(article);
            if (item == null)
            {
                return null;
            }
            item.StockOut(amount);
            return item;
        }
        public Item? FindByArticle(string article)
        {
            if (!_items.TryGetValue(Item.NormalizeArticle(article), out Item? item))
            {
                return null;
            }
            return item;
        }
        public List<Item> SearchByName(string name)
        {
            return _items.Values.Where(v => v.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        public List<Item> FilterByCategory(Category category)
        {
            return _items.Values.Where(v => v.Category == category).ToList();
        }
        public List<Item> GetAllItems()
        {
            return _items.Values.ToList();
        }

    }
}
