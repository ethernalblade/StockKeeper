namespace StockKeeper
{
    class Item
    {
        public string Article { get; } = string.Empty;
        private string _name = string.Empty;
        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                { throw new ArgumentException($"{nameof(Name)} cannot be null or empty", nameof(Name)); }
                else { _name = value; }
            }
        }
        private Category _category;
        public Category Category
        {
            get { return _category; }
            set
            {
                if (!Enum.IsDefined(typeof(Category), value))
                { throw new ArgumentException($"{nameof(Category)} is not a valid enum value", nameof(Category)); }
                else { _category = value; }
            }
        }
        private decimal _price = 0;
        public decimal Price
        {
            get { return _price; }
            set
            {
                if (value < 0)
                { throw new ArgumentOutOfRangeException(nameof(Price), $"{nameof(Price)} cannot be negative"); }
                else { _price = value; }
            }
        }
    
        public int Amount { get; private set; }
        public int MinimumAmount { get; private set; }

        public Item(string article, string name, Category category, decimal price, int amount, int minimumAmount)
        {
            Article = NormalizeArticle(article);
            if (string.IsNullOrWhiteSpace(Article))
            {
                throw new ArgumentException($"{nameof(article)} cannot be null or empty", nameof(article));
            }
            Name = name;
            Category = category;
            Price = price;
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), $"{nameof(amount)} cannot be negative");
            }
            Amount = amount;
            SetMinimumAmount(minimumAmount);
        }
        public void StockIn(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), $"{nameof(amount)} must be greater than zero");
            }
            Amount += amount;
        }
        public void StockOut(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), $"{nameof(amount)} must be greater than zero");
            }
            if (amount > Amount)
            {
                throw new InvalidOperationException($"Amount cannot be greater than current stock. Current stock: {Amount}");
            }
            Amount -= amount;
        }
        public void SetMinimumAmount(int minimumAmount)
        {
            if (minimumAmount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(minimumAmount), $"{nameof(minimumAmount)} cannot be negative");
            }
            MinimumAmount = minimumAmount;

        }
        public static string NormalizeArticle(string? article)
        {
            return article?.Replace(" ", "") ?? string.Empty;
        }

    }
}
