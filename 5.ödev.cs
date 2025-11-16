// ===============================
// ÖĞRENCİ YÖNETİM PROJESİ (ASP.NET Core MVC)
// Basit CRUD: Ekle / Sil / Düzenle
// Tek tablo: Öğrenci
// ===============================

// ===============================
// 1) MODEL
// ===============================
using System.ComponentModel.DataAnnotations;

public class Ogrenci
{
    public int Id { get; set; }

    [Required]
    public string AdSoyad { get; set; }

    [Required]
    public string Numara { get; set; }

    public string Sinif { get; set; }
}

// ===============================
// 2) DB CONTEXT
// ===============================
using Microsoft.EntityFrameworkCore;

public class OkulContext : DbContext
{
    public OkulContext(DbContextOptions<OkulContext> options) : base(options) {}

    public DbSet<Ogrenci> Ogrenciler { get; set; }
}

// ===============================
// 3) ÖĞRENCİ CONTROLLER (Ekle-Sil-Düzenle)
// ===============================
using Microsoft.AspNetCore.Mvc;
using System.Linq;

public class OgrenciController : Controller
{
    private readonly OkulContext _db;
    public OgrenciController(OkulContext db)
    {
        _db = db;
    }

    // LİSTELEME
    public IActionResult Index()
    {
        return View(_db.Ogrenciler.ToList());
    }

    // EKLE GET
    public IActionResult Ekle()
    {
        return View();
    }

    // EKLE POST
    [HttpPost]
    public IActionResult Ekle(Ogrenci o)
    {
        if (ModelState.IsValid)
        {
            _db.Ogrenciler.Add(o);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(o);
    }

    // DÜZENLE GET
    public IActionResult Duzenle(int id)
    {
        var ogr = _db.Ogrenciler.Find(id);
        return View(ogr);
    }

    // DÜZENLE POST
    [HttpPost]
    public IActionResult Duzenle(Ogrenci o)
    {
        if (ModelState.IsValid)
        {
            _db.Ogrenciler.Update(o);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(o);
    }

    // SİL
    public IActionResult Sil(int id)
    {
        var ogr = _db.Ogrenciler.Find(id);
        _db.Ogrenciler.Remove(ogr);
        _db.SaveChanges();
        return RedirectToAction("Index");
    }
}

// ===============================
// 4) VIEW ÖRNEKLERİ
// ===============================
// ---- Index.cshtml ----
@model List<Ogrenci>
<h2>Öğrenci Listesi</h2>
<a href="/Ogrenci/Ekle">Yeni Öğrenci Ekle</a>
<table border="1" cellpadding="6">
    <tr>
        <th>ID</th>
        <th>Ad Soyad</th>
        <th>Numara</th>
        <th>Sınıf</th>
        <th>İşlemler</th>
    </tr>
@foreach (var o in Model)
{
    <tr>
        <td>@o.Id</td>
        <td>@o.AdSoyad</td>
        <td>@o.Numara</td>
        <td>@o.Sinif</td>
        <td>
            <a href="/Ogrenci/Duzenle/@o.Id">Düzenle</a> |
            <a href="/Ogrenci/Sil/@o.Id">Sil</a>
        </td>
    </tr>
}
</table>

// ---- Ekle.cshtml ----
@model Ogrenci
<h2>Öğrenci Ekle</h2>
<form asp-action="Ekle" method="post">
    <label>Ad Soyad:</label>
    <input asp-for="AdSoyad" /> <br/>

    <label>Numara:</label>
    <input asp-for="Numara" /> <br/>

    <label>Sınıf:</label>
    <input asp-for="Sinif" /> <br/>

    <button type="submit">Kaydet</button>
</form>

// ---- Duzenle.cshtml ----
@model Ogrenci
<h2>Öğrenci Düzenle</h2>
<form asp-action="Duzenle" method="post">
    <input type="hidden" asp-for="Id" />

    <label>Ad Soyad:</label>
    <input asp-for="AdSoyad" /> <br/>

    <label>Numara:</label>
    <input asp-for="Numara" /> <br/>

    <label>Sınıf:</label>
    <input asp-for="Sinif" /> <br/>

    <button type="submit">Güncelle</button>
</form>
