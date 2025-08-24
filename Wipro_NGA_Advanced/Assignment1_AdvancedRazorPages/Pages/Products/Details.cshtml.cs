using Microsoft.AspNetCore.Mvc.RazorPages;

public class ProductsDetailsModel : PageModel
{
    private readonly ProductStore _store;
    public ProductsDetailsModel(ProductStore store) => _store = store;

    public Product? Product { get; private set; }

    public void OnGet(int id)
    {
        Product = _store.Find(id);
    }
}