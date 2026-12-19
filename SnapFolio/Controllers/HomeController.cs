using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SnapFolio.Infrastructure.Data;
using SnapFolio.Domain.Models;
using SnapFolio.ViewModels;
using System.Diagnostics;

namespace SnapFolio.Controllers
{
    public class HomeController(ApplicationDbContext context) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }
        public IActionResult Portfolio()
        {
            PortofolioVm portofolioVm = new PortofolioVm
            {
                Projects = context.Projects
                .Include(p => p.Images)
                .ToList()
            };
            return View(portofolioVm);
        }
        public IActionResult Services()
        {
            return View();
        }
        public IActionResult Testimonials()
        {
            return View();
        }
        public IActionResult Stats()
        {
            return View();
        }
        public IActionResult Skills()
        {
            return View();
        }
        public IActionResult Resume()
        {
            return View();
        }
        public IActionResult Hero()
        {
            return View();
        }
    }
}
