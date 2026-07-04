using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    // عرض صفحة Login
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // عند الضغط على Login
    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        return RedirectToAction("Index", "Employee");
    }

    // عرض صفحة Register
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    // عند الضغط على Create Account
    [HttpPost]
    public IActionResult Register(string fullname, string email, string username, string password)
    {
        // مؤقتًا يرجع المستخدم إلى صفحة Login
        return RedirectToAction("Login");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}