using BookStoreApp.Models;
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

public class AuthorController : Controller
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
    public AuthorController(IHttpClientFactory httpClientFactory)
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

        var response = await _httpClient.GetAsync("api/Author");

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = "Failed to load books.";
            return View(new List<Author>());
        }

        var json = await response.Content.ReadAsStringAsync();
        var authors = JsonConvert.DeserializeObject<List<Author>>(json);

        return View(authors);
    }
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Author model)
    {
        if (!ModelState.IsValid)
            return View(model);

        SetJwtHeader();

        var content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/Author", content);

        if (response.IsSuccessStatusCode)

            return RedirectToAction("Index");


        ModelState.AddModelError("", "Failed to create Author.");
        return View(model);
    }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        SetJwtHeader();

        var response = await _httpClient.GetAsync($"api/Author/{id}");
        if (!response.IsSuccessStatusCode)
            
        return RedirectToAction("Index");

        var json = await response.Content.ReadAsStringAsync();
        var author = JsonConvert.DeserializeObject<Author>(json);

        return View(author);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(Author model)
    {
        if (!ModelState.IsValid)
            return View(model);

        SetJwtHeader();

        var content = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"api/Author/{model.Id}", content);

        if (response.IsSuccessStatusCode)

            return RedirectToAction("Index");

        ModelState.AddModelError("", "Failed to update Author.");
        return View(model);
    }
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        SetJwtHeader();

        var response = await _httpClient.GetAsync($"api/Author/{id}");
        if (!response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        var json = await response.Content.ReadAsStringAsync();
        var author = JsonConvert.DeserializeObject<Author>(json);

        return View(author);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        SetJwtHeader();

        var response = await _httpClient.GetAsync($"api/Author/{id}");
        if (!response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        var json = await response.Content.ReadAsStringAsync();
        var author = JsonConvert.DeserializeObject<Author>(json);

        return View(author);
    }
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        SetJwtHeader();

        var response = await _httpClient.DeleteAsync($"api/Author/{id}");
        if (response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        ModelState.AddModelError("", "Failed to delete Author.");
        return RedirectToAction("Delete", new { id = id });
    }

}

