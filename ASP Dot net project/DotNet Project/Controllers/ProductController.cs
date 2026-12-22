// =====================================================================
// FILE: Controllers/ProductsController.cs
// LAYER: Controller
// WHAT THIS FILE DOES:
//   Everything about products: list, add, edit, delete  (called CRUD:
//   Create, Read, Update, Delete).
//
// URL -> ACTION MAP (from the route "{controller}/{action}/{id?}"):
//   GET  /Products              -> Index()          list all
//   GET  /Products/Create       -> Create()         show empty form
//   POST /Products/Create       -> Create(model)    save new product
//   GET  /Products/Edit/3       -> Edit(3)          show filled form
//   POST /Products/Edit/3       -> Edit(3, model)   save changes
//   GET  /Products/Delete/3     -> Delete(3)        "are you sure?"
//   POST /Products/Delete/3     -> DeleteConfirmed(3)  really delete
//
// THE GET / POST PAIR:
//   GET  = "show me the form"  (safe, changes nothing)
//   POST = "here is the filled form, save it" (changes data)
// =====================================================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
// using OrderManagement.Mvc.Data;
// using OrderManagement.Mvc.Models;
// using OrderManagement.Mvc.ViewModels;
// using OrderManagement.Web.Data;
// using OrderManagement.Web.Models;
// using OrderManagement.Web.ViewModels;

namespace OrderManagement.Mvc.Controllers;

public class ProductsController : Controller
{
    private readonly AppDBContext _db;

    public ProductsController(AppDBContext db)
    {
        _db = db;
    }

    // -----------------------------------------------------------------
    // GET /Products   -> the product list
    // -----------------------------------------------------------------
    public async Task<IActionResult> Index()
    {
        // OrderBy(p => p.Name) = sort A to Z by name.
        // ToListAsync()        = run the query NOW and give back a List<Product>.
        var products = await _db.Products.OrderBy(p => p.Name).ToListAsync();

        // The view (Views/Products/Index.cshtml) says "@model List<Product>",
        // so we must pass exactly that type.
        return View(products);
    }

    // -----------------------------------------------------------------
    // GET /Products/Create   -> show an EMPTY form
    // -----------------------------------------------------------------
    // [HttpGet] = only answer GET requests. (GET is the default, but writing
    //             it makes the GET/POST pair easy to see.)
    [HttpGet]
    public IActionResult Create()
    {
        // Not async: nothing slow to wait for, we just show a blank form.
        // "Form" = the view name. Create and Edit SHARE one view: Views/Products/Form.cshtml
        return View("Form", new ProductFormViewModel());
    }

    // -----------------------------------------------------------------
    // POST /Products/Create   -> the user pressed "Add product"
    // -----------------------------------------------------------------
    // [HttpPost]                 = only answer POST requests (form submits).
    // [ValidateAntiForgeryToken] = SECURITY: the form must carry the hidden
    //     token that our own page added. Stops other websites from secretly
    //     submitting forms to our site (an attack called CSRF).
    // ProductFormViewModel model = MODEL BINDING: MVC reads the posted form
    //     fields (Name, Price, Stock) and builds this object for us.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        // ModelState = the result of checking the [Required], [Range] ... rules.
        // IsValid is false if ANY rule failed.
        if (!ModelState.IsValid)
        {
            // Show the SAME form again. The view shows the error messages
            // next to each box (asp-validation-for) and keeps what was typed.
            return View("Form", model);
        }

        // Our own extra rule: no two products with the same name.
        // AnyAsync = "is there at least one row that matches?" -> true / false.
        // .Trim() removes spaces at the start and end.  .ToLower() = small letters.
        var name = model.Name.Trim();
        var exists = await _db.Products.AnyAsync(p => p.Name.ToLower() == name.ToLower());
        if (exists)
        {
            // AddModelError(field, message) -> the error appears under that box.
            // nameof(model.Name) = the text "Name", but checked by the compiler
            //   (if we rename the property, this updates too).
            ModelState.AddModelError(nameof(model.Name), "A product with this name already exists.");
            return View("Form", model);
        }

        // Copy from the ViewModel (screen shape) to the Entity (database shape).
        var product = new Product
        {
            Name = name,
            Price = model.Price,
            Stock = model.Stock
        };

        _db.Products.Add(product);          // mark as "to be INSERTed"
        await _db.SaveChangesAsync();       // NOW the INSERT really runs

        // TempData = a message that survives ONE redirect, then disappears.
        //   The layout shows it as a green banner on the next page.
        // $"..." = INTERPOLATED STRING: values inside { } are filled in.
        TempData["Success"] = $"Product '{product.Name}' was added.";

        // POST-REDIRECT-GET pattern: after saving, REDIRECT to the list.
        //   If the user presses F5 on the list, the browser repeats a harmless
        //   GET, not the POST, so the product is not added twice.
        // nameof(Index) = "Index", checked by the compiler.
        return RedirectToAction(nameof(Index));
    }

    // -----------------------------------------------------------------
    // GET /Products/Edit/3   -> show the form, FILLED with product 3
    // -----------------------------------------------------------------
    // int id = comes from the URL's {id} part (route value).
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        // FindAsync(id) = find by PRIMARY KEY. Gives null if there is none.
        var product = await _db.Products.FindAsync(id);

        // is null = "is there no value?"  (same idea as == null)
        if (product is null)
        {
            // NotFound() = HTTP 404 page.
            return NotFound();
        }

        // Entity -> ViewModel, so the form starts with the current values.
        var model = new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock
        };
        return View("Form", model);
    }

    // -----------------------------------------------------------------
    // POST /Products/Edit/3   -> save the changes
    // -----------------------------------------------------------------
    // [FromRoute] int id = take id ONLY from the URL (/Products/Edit/3).
    //   Without it, MVC would also look in the FORM, find the hidden "Id"
    //   field (names are not case-sensitive) and use that instead, which
    //   would make the safety check below useless.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit([FromRoute] int id, ProductFormViewModel model)
    {
        // The id in the URL and the hidden Id in the form must agree.
        // BadRequest() = HTTP 400 "you sent something wrong".
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View("Form", model);
        }

        var product = await _db.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        var name = model.Name.Trim();
        // && = AND. "Same name AND a DIFFERENT product" -> duplicate.
        var duplicate = await _db.Products.AnyAsync(p => p.Id != id && p.Name.ToLower() == name.ToLower());
        if (duplicate)
        {
            ModelState.AddModelError(nameof(model.Name), "Another product already has this name.");
            return View("Form", model);
        }

        // CHANGE TRACKING: EF Core loaded "product" and is watching it.
        // We just change its properties; SaveChangesAsync works out the UPDATE.
        product.Name = name;
        product.Price = model.Price;
        product.Stock = model.Stock;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Product '{product.Name}' was updated.";
        return RedirectToAction(nameof(Index));
    }

    // -----------------------------------------------------------------
    // GET /Products/Delete/3   -> "Are you sure?" page
    // -----------------------------------------------------------------
    // Deleting is never done by a GET (a link). A GET only ASKS.
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        // ViewBag = a quick "bag" to pass small EXTRA values to the view.
        //   It is dynamic (no type checking), so use it only for small things.
        //   Here: how many order lines use this product.
        ViewBag.UsedInOrders = await _db.OrderItems.CountAsync(i => i.ProductId == id);

        return View(product);
    }

    // -----------------------------------------------------------------
    // POST /Products/Delete/3   -> really delete
    // -----------------------------------------------------------------
    // C# can't have two methods with the same name AND same parameters
    // (Delete(int) twice). So the method is called DeleteConfirmed, and
    // [ActionName("Delete")] tells MVC: "for the URL, my name is Delete".
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        // Old orders still show the product correctly, because OrderItem
        // keeps its own SNAPSHOT of the name and price.
        _db.Products.Remove(product);       // mark as "to be DELETEd"
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Product '{product.Name}' was deleted.";
        return RedirectToAction(nameof(Index));
    }
}