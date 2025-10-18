using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vet.Models;
using Vet.Data;

public class MamaController : Controller
{
    private readonly VetContext _context;

    public MamaController(VetContext context)
    {
        _context = context;
    }

    /*Kullanıcıya mama önerilerini listeler (get)*/
    public async Task<IActionResult> Index(string marka, string hayvanTuru, string yasAraligi)
    {
        
        ViewBag.MamaMarkalari = await _context.Mamalar.Select(m => m.Marka).Distinct().ToListAsync();
        ViewBag.HayvanTurleri = await _context.Mamalar.Select(m => m.HayvanTürü).Distinct().ToListAsync();
        ViewBag.YasAraliklari = await _context.Mamalar.Select(m => m.YaşAralığı).Distinct().ToListAsync();

        ViewBag.SelectedMarka = marka;
        ViewBag.SelectedHayvanTuru = hayvanTuru;
        ViewBag.SelectedYasAraligi = yasAraligi;

        var mamalar = _context.Mamalar.AsQueryable();

        if (!string.IsNullOrEmpty(marka))
            mamalar = mamalar.Where(m => m.Marka == marka);

        if (!string.IsNullOrEmpty(hayvanTuru))
            mamalar = mamalar.Where(m => m.HayvanTürü == hayvanTuru);

        if (!string.IsNullOrEmpty(yasAraligi))
            mamalar = mamalar.Where(m => m.YaşAralığı == yasAraligi);

        var sonuc = await mamalar.ToListAsync();
        return View(sonuc);
    }

    
    /*Admin panelini açar*/
    public async Task<IActionResult> Admin()
    {
        var mamalar = await _context.Mamalar.ToListAsync();

        if (mamalar == null)
        {
            return View(new List<Mama>()); 
        }

        return View(mamalar);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var mama = await _context.Mamalar.FindAsync(id);
        if (mama != null)
        {
            _context.Mamalar.Remove(mama);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Admin");
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Mama mama)
    {
        if (ModelState.IsValid)
        {
            _context.Mamalar.Update(mama);
            await _context.SaveChangesAsync();
            return RedirectToAction("Admin");
        }
        return View("Admin");
    }


    [HttpPost]
    public async Task<IActionResult> Create(Mama mama)
    {
        if (ModelState.IsValid)
        {
            _context.Mamalar.Add(mama);
            await _context.SaveChangesAsync();
            return RedirectToAction("Admin");
        }

        return View("Admin");
    }


}

