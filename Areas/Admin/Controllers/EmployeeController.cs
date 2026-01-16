using System.Threading.Tasks;
using Dewi.Contexts;
using Dewi.Helpers;
using Dewi.Models;
using Dewi.ViewModels.EmployeeViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dewi.Areas.Admin.Controllers;

[Area("Admin")]
public class EmployeeController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private string _folderpath;

    public EmployeeController(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
        _folderpath = Path.Combine(_environment.WebRootPath, "assets", "img", "team");
    }

    public async Task<IActionResult> Index()
    {
        var employees = await _context.Employees.Select(x => new EmployeeGetVM()
        {
            Id = x.Id,
            FirstName = x.FirstName,
            LastName = x.LastName,
            ImagePath = x.ImagePath,
            ProfessionName = x.Profession.Name
        }).ToListAsync();

        return View(employees);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await _sendProfessionsWithViewBag();

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeCreateVM vm)
    {
        await _sendProfessionsWithViewBag();
        if (!ModelState.IsValid)
            return View(vm);

        var isExistProfession = await _context.Professions.AnyAsync(x => x.Id == vm.ProfessionId);

        if (!isExistProfession)
        {
            ModelState.AddModelError("ProfessionId", "This Profession Doesn't exist");
            return View(vm);
        }

        if (!vm.Image.CheckSize(2))
        {
            ModelState.AddModelError("Image", "Image size muts be less than 2 mb");
            return View(vm);
        }

        if (!vm.Image.CheckType("image"))
        {
            ModelState.AddModelError("Image", "File must be type of Image");
            return View(vm);
        }

        string uniqueFilePath = await vm.Image.UploadFileAsync(_folderpath);

        Employee employee = new()
        {
            FirstName = vm.FirstName,
            LastName = vm.LastName,
            ProfessionId = vm.ProfessionId,
            ImagePath = uniqueFilePath
        };

        await _context.Employees.AddAsync(employee);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _context.Employees.FindAsync(id);
        if (employee is null)
        {
            return NotFound();
        }

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

        string deletedImagePath = Path.Combine(_folderpath, employee.ImagePath);

        ExtensionMethods.DeleteFile(deletedImagePath);

        return RedirectToAction(nameof(Index));

    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        await _sendProfessionsWithViewBag();

        var employee = await _context.Employees.FindAsync(id);
        if (employee is null)
            return NotFound();

        EmployeeUpdateVM vm = new()
        {
            Id = id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            ProfessionId = employee.ProfessionId
        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Update(EmployeeUpdateVM vm)
    {
        await _sendProfessionsWithViewBag();
        if (!ModelState.IsValid)
            return View(vm);

        var isExistProfession = await _context.Professions.AnyAsync(x => x.Id == vm.ProfessionId);

        if (!isExistProfession)
        {
            ModelState.AddModelError("ProfessionId", "This Profession Doesn't exist");
            return View(vm);
        }

        if (!vm.Image?.CheckSize(2) ?? false)
        {
            ModelState.AddModelError("Image", "Image size muts be less than 2 mb");
            return View(vm);
        }

        if (!vm.Image?.CheckType("image") ?? false)
        {
            ModelState.AddModelError("Image", "File must be type of Image");
            return View(vm);
        }

        var existEmployee = await _context.Employees.FindAsync(vm.Id);
        if (existEmployee is null)
            return BadRequest();

        existEmployee.FirstName = vm.FirstName;
        existEmployee.LastName = vm.LastName;
        existEmployee.ProfessionId = vm.ProfessionId;

        if (vm.Image is { })
        {
            string newImagePath = await vm.Image.UploadFileAsync(_folderpath);
            string oldImagePath = Path.Combine(_folderpath, existEmployee.ImagePath);
            ExtensionMethods.DeleteFile(oldImagePath);
            existEmployee.ImagePath = newImagePath;
        }

        _context.Employees.Update(existEmployee);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task _sendProfessionsWithViewBag()
    {
        var professions = await _context.Professions.ToListAsync();
        ViewBag.Professions = professions;

    }
}
