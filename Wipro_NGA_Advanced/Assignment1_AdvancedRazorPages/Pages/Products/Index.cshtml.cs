using Microsoft.AspNetCore.Mvc.RazorPages;

public class ProductsIndexModel : PageModel
{
    private readonly ProductStore _store;
    public ProductsIndexModel(ProductStore store) => _store = store;

    public IReadOnlyList<Product> Products { get; private set; } = Array.Empty<Product>();

    public void OnGet()
    {
        Products = _store.All;
    }
}