using Microsoft.AspNetCore.Mvc;
using UrasAydin_sinav.Models;

namespace UrasAydin_sinav.Controllers;

public class HomeController : Controller
{
    private readonly KampusContext _db;
    public HomeController(KampusContext db) { _db = db; }

    // GÖREV 4: Özel Rota Tanımlaması
    [Route("Etkinlikler")]
    [HttpGet]
    public IActionResult Index() {
        return View(_db.Etkinlikler.OrderBy(e => e.Tarih).ToList());
    }

    [HttpPost]
    public IActionResult Ekle(Etkinlik yeniEtkinlik) {
        if (ModelState.IsValid) {
            _db.Etkinlikler.Add(yeniEtkinlik);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        return View("Index", _db.Etkinlikler.ToList());
    }

    // GÖREV 1: Veritabanından Etkinlik Silme Metodu
    [HttpPost]
    public IActionResult Sil(int Id) {
        var etkinlik = _db.Etkinlikler.Find(Id);
        if (etkinlik != null) {
            _db.Etkinlikler.Remove(etkinlik);
            _db.SaveChanges();
        }
        return RedirectToAction("Index");
    }
}