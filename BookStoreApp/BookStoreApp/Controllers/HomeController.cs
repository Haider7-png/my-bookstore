using BookStoreApp.Models.BookStoreApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Policy;
using System.Text;

public class HomeController : Controller
{
    private readonly HttpClient _httpClient;
    private void SetJwtHeader()
    {
        var token = HttpContext.Session.GetString("JWToken");
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }
    public HomeController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri("http://localhost:5014/"); // your API base URL
    }

    public async Task<IActionResult> Index()
    {
        var token = HttpContext.Session.GetString("JWToken");
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var response = await _httpClient.GetAsync("api/book");

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = "Failed to load books.";
            return View(new List<Book>());
        }

        var json = await response.Content.ReadAsStringAsync();
        var books = JsonConvert.DeserializeObject<List<Book>>(json);

        return View(books);
    }
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(Book model)
    {
        if (!ModelState.IsValid)
            return View(model);

        SetJwtHeader();

        var content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/book", content);

        if (response.IsSuccessStatusCode)
        
            return RedirectToAction("Index");
        

        ModelState.AddModelError("", "Failed to create book.");
        return View(model);
    }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        SetJwtHeader();

        var response = await _httpClient.GetAsync($"api/book/{id}");
        if (!response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        var json = await response.Content.ReadAsStringAsync();
        var book = JsonConvert.DeserializeObject<Book>(json);

        return View(book);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(Book model)
    {
        if (!ModelState.IsValid)
            return View(model);

        SetJwtHeader();

        var content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"api/book/{model.Id}", content);

        if (response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        ModelState.AddModelError("", "Failed to update book.");
        return View(model);
    }
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        SetJwtHeader();

        var response = await _httpClient.GetAsync($"api/book/{id}");
        if (!response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        var json = await response.Content.ReadAsStringAsync();
        var book = JsonConvert.DeserializeObject<Book>(json);

        return View(book);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        SetJwtHeader();

        var response = await _httpClient.GetAsync($"api/book/{id}");
        if (!response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        var json = await response.Content.ReadAsStringAsync();
        var book = JsonConvert.DeserializeObject<Book>(json);

        return View(book);
    }
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        SetJwtHeader();

        var response = await _httpClient.DeleteAsync($"api/book/{id}");
        if (response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        ModelState.AddModelError("", "Failed to delete book.");
        return RedirectToAction("Delete", new { id = id });
    }

}

