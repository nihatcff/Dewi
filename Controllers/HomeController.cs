using System.Diagnostics;
using System.Threading.Tasks;
using Dewi.Contexts;
using Dewi.ViewModels.EmployeeViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dewi.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {
       public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees.Select(x=>new EmployeeGetVM()
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                ImagePath = x.ImagePath,
                ProfessionName = x.Profession.Name
            }).ToListAsync();

            return View(employees);
        }
    }
}
