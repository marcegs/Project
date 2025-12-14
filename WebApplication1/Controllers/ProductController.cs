using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using System.Net.Http.Json;

namespace WebApplication1.Controllers;

public class ProductController : Controller
{
    private readonly HttpClient _httpClient;
    private const string ApiBaseUrl = "http://webapi:80/api/product";

    public ProductController(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // GET: Product
    public async Task<IActionResult> Index()
    {
        try
        {
            var products = await _httpClient.GetFromJsonAsync<List<ProductViewModel>>(ApiBaseUrl);
            return View(products ?? new List<ProductViewModel>());
        }
        catch
        {
            return View(new List<ProductViewModel>());
        }
    }

    // GET: Product/Details/5
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var product = await _httpClient.GetFromJsonAsync<ProductViewModel>($"{ApiBaseUrl}/{id}");
            if (product == null)
                return NotFound();
            return View(product);
        }
        catch
        {
            return NotFound();
        }
    }

    // GET: Product/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Product/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,Stock")] ProductViewModel product)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(ApiBaseUrl, product);
                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));
            }
            catch
            {
            }
        }
        return View(product);
    }

    // GET: Product/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var product = await _httpClient.GetFromJsonAsync<ProductViewModel>($"{ApiBaseUrl}/{id}");
            if (product == null)
                return NotFound();
            return View(product);
        }
        catch
        {
            return NotFound();
        }
    }

    // POST: Product/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Stock")] ProductViewModel product)
    {
        if (id != product.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"{ApiBaseUrl}/{id}", product);
                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));
            }
            catch
            {
            }
        }
        return View(product);
    }

    // GET: Product/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var product = await _httpClient.GetFromJsonAsync<ProductViewModel>($"{ApiBaseUrl}/{id}");
            if (product == null)
                return NotFound();
            return View(product);
        }
        catch
        {
            return NotFound();
        }
    }

    // POST: Product/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"{ApiBaseUrl}/{id}");
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));
        }
        catch
        {
        }
        return RedirectToAction(nameof(Index));
    }
}
