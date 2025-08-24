using Microsoft.AspNetCore.Mvc.RazorPages;
using Assignment1_RazorPages.Models;
using System.Collections.Generic;

namespace Assignment1_RazorPages.Pages.Products
{
    public class IndexModel : PageModel
    {
        public List<Product> Products { get; set; } = new List<Product>();

        public void OnGet()
        {
            Products.Add(new Product { ProductID = 1, Name = "Laptop", Description = "High performance laptop", Categories = new List<Category> { new Category { CategoryID = 1, Name = "Electronics" } } });
            Products.Add(new Product { ProductID = 2, Name = "Shirt", Description = "Cotton Shirt", Categories = new List<Category> { new Category { CategoryID = 2, Name = "Clothing" } } });
        }
    }
}
