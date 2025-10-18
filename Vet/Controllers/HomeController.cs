using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Vet.Models;
 
namespace Vet.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Hakkımızda() => View();
        public IActionResult Hizmetler() => View();
        public IActionResult Iletişim() => View();

    }
}