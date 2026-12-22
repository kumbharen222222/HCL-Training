using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Data;
using OrderManagement.Models;
using OrderManagement.ViewModels;

namespace OrderManagement.Controllers;

public class HomeController : Controller
{
    private readonly AppDBContext _dbContext;

    public HomeController(AppDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = new DashboardViewModel
        {
            ProductCount = await _dbContext.Products.CountAsync(),
            OrderCount = await _dbContext.Orders.CountAsync(),
            Revenue = await _dbContext.Orders
                .Where(order => order.status != OrderStatus.Cancelled)
                .SumAsync(order => order.total),
            LowStockCount = await _dbContext.Products.CountAsync(product => product.Stock < 10),
            RecentOrders = await _dbContext.Orders
                .OrderByDescending(order => order.createdAt)
                .Take(5)
                .ToListAsync()
        };

        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
