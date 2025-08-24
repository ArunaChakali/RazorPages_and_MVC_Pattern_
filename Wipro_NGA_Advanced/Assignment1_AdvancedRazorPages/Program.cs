using Microsoft.AspNetCore.Mvc.RazorPages;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    // Custom route: /Products/{id}
    options.Conventions.AddPageRoute("/Products/Details", "/Products/{id:int}");
});
builder.Services.AddSingleton<ProductStore>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();

app.Run();

// Models
public class Category
{
    public int CategoryID { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class Product
{
    public int ProductID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<Category> Categories { get; set; } = new();
}

// In-memory store (for demo/testing)
public class ProductStore
{
    private readonly List<Product> _products = new();
    private int _nextId = 1;
    private int _nextCatId = 1;

    public IReadOnlyList<Product> All => _products;

    public Product Add(string name, string? description, IEnumerable<string> categoryNames)
    {
        var product = new Product
        {
            ProductID = _nextId++,
            Name = name,
            Description = description ?? string.Empty,
            Categories = categoryNames.Where(c => !string.IsNullOrWhiteSpace(c))
                                     .Select(c => new Category { CategoryID = _nextCatId++, Name = c.Trim() })
                                     .ToList()
        };
        _products.Add(product);
        return product;
    }

    public Product? Find(int id) => _products.FirstOrDefault(p => p.ProductID == id);
}