using Microsoft.AspNetCore.Mvc;
using ProductStoreMVC.Data;
using ProductStoreMVC.Models;
using Microsoft.AspNetCore.Authorization;


namespace ProductStoreMVC.Controllers;


public class ProductsController : Controller
{
    private readonly ApplicationDbContext _context;
    public ProductsController(ApplicationDbContext context)
{
    _context = context;
}
    [HttpGet]
    public IActionResult GetAllProducts()
    {
        var products = _context.Products.ToList();
        return Json(products);
    }
    public IActionResult Index(string search)
{
    var products = _context.Products.ToList();

    if (!string.IsNullOrEmpty(search))
    {
        products = products
            .Where(p => p.ProductName
            .Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    return View(products);
}
    public IActionResult Details(int id)
    {
        var product = _context.Products.FirstOrDefault(p => p.Id == id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        var product = _context.Products.FirstOrDefault(p => p.Id == id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult ConfirmDelete(int id)
    {
        var product = _context.Products.FirstOrDefault(p => p.Id == id);

        if (product != null)
        {
            _context.Products.Remove(product);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
    [Authorize(Roles = "Admin")]
    public IActionResult Edit(int id)
    {
        var product = _context.Products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Edit(Product updatedProduct)
    {
        var product = _context.Products.FirstOrDefault(p => p.Id == updatedProduct.Id);

        if (product == null)
        {
            return NotFound();
        }

        product.ProductName = updatedProduct.ProductName;
        product.Description = updatedProduct.Description;
        product.Image = updatedProduct.Image;

        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public IActionResult Create(Product product)
    {
        _context.Products.Add(product);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
{
    return View();
}
}