using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

public class ProductsAddModel : PageModel
{
    private readonly ProductStore _store;
    public ProductsAddModel(ProductStore store) => _store = store;

    [BindProperty, Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [BindProperty, StringLength(500)]
    public string? Description { get; set; }

    [BindProperty]
    public List<string> CategoryNames { get; set; } = new();

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var product = _store.Add(Name, Description, CategoryNames);
        return RedirectToPage("Details", new { id = product.ProductID });
    }
}