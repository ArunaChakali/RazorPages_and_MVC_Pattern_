# Assignment 1 — Advanced Razor Pages

Features implemented:
- **Complex model binding**: `Product` with a collection of `Category` objects.
- **Add Product** page binds a list of category names (`CategoryNames[i]`).
- **Partial view** `_ProductSummary.cshtml` used to render each product in the list.
- **Custom routing**: `/Products/{id:int}` maps to `Products/Details` via `RazorPagesOptions.Conventions` and `@page "{id:int}"`.
- Polished UI via `wwwroot/css/site.css`.

## Run

```bash
dotnet build
dotnet run
```

Open `https://localhost:5001` (or the URL in console).

## Pages
- `/Products/Index` — List of products (renders partial for each).
- `/Products/Add` — Form to add a product with multiple categories (dynamic add/remove rows).
- `/Products/{id}` — Details page (custom route).

> Data is stored in-memory for demonstration.