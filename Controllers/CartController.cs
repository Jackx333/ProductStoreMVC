
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductStoreMVC.Data;
using ProductStoreMVC.Models;

namespace ProductStoreMVC.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly ApplicationDbContext _context;

    private readonly UserManager<IdentityUser> _userManager;

    public CartController(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager)
    {
        _context = context;

        _userManager = userManager;
    }

    // View Cart
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        var cartItems = await _context.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == user.Id)
            .ToListAsync();

        return View(cartItems);
    }

    // Add To Cart
    public async Task<IActionResult> AddToCart(int productId)
    {
        var user = await _userManager.GetUserAsync(User);

        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(c =>
                c.ProductId == productId &&
                c.UserId == user.Id);

        if (existingItem != null)
        {
            existingItem.Quantity++;
        }
        else
        {
            var cartItem = new CartItem
            {
                ProductId = productId,
                Quantity = 1,
                UserId = user.Id
            };

            _context.CartItems.Add(cartItem);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    // Remove From Cart
    public async Task<IActionResult> Remove(int id)
    {
        var cartItem = await _context.CartItems.FindAsync(id);

        if (cartItem != null)
        {
            _context.CartItems.Remove(cartItem);

            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }
}

