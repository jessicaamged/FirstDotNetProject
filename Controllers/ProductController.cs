using Microsoft.AspNetCore.Mvc;
using FirstDotNetProject.Interfaces;
using FirstDotNetProject.Models;

namespace FirstDotNetProject.Controllers;

public class ProductController : Controller
{
    private readonly IProductRepository _productRepository;

    public ProductController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public IActionResult Index()
    {
        var products = _productRepository.GetAll();
        return View(products);
    }

    public IActionResult Details(int id)
    {
        var product = _productRepository.GetById(id);
        if (product == null) return NotFound();
        return View(product);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Product product)
    {
        if (ModelState.IsValid)
        {
            _productRepository.Add(product);
            return RedirectToAction(nameof(Index));
        }
        return View(product);
    }
}