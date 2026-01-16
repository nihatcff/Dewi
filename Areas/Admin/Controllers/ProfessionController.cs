using System.Threading.Tasks;
using Dewi.Contexts;
using Dewi.Models;
using Dewi.ViewModels.ProfessionViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dewi.Areas.Admin.Controllers;
[Area("Admin")]
public class ProfessionController(AppDbContext _context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var professions = await _context.Professions.Select(x=>new ProfessionGetVM()
        {
            Id = x.Id,
            Name = x.Name
        }).ToListAsync();

        return View(professions);
    }
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProfessionCreateVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        Profession profession = new()
        {
            Name = vm.Name
        };

        await _context.Professions.AddAsync(profession);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var profession = await _context.Professions.FindAsync(id);

        if (profession is null)
            return NotFound();

        _context.Remove(profession);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var profession = await _context.Professions.FindAsync(id);
        if (profession is null)
            return NotFound();

        ProfessionUpdateVM vm = new()
        {
            Id = id,
            Name = profession.Name
        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Update(ProfessionUpdateVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var existProfession = await _context.Professions.FindAsync(vm.Id);
        if (existProfession is null)
            return BadRequest();

        existProfession.Name = vm.Name;

        _context.Professions.Update(existProfession);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
