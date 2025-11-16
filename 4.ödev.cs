// ASP.NET Core MVC - Kitap ve Üye CRUD Örneği
// -----------------------------
// MODELS
// -----------------------------
using System.ComponentModel.DataAnnotations;

public class Kitap
{
    public int Id { get; set; }

    [Required]
    public string Ad { get; set; }

    public string Yazar { get; set; }
}

public class Uye
{
    public int Id { get; set; }
    public string AdSoyad { get; set; }
    public string Email { get; set; }
    public bool AktifMi { get; set; } = true;
}

// -----------------------------
// DB CONTEXT
// -----------------------------
using Microsoft.EntityFrameworkCore;

public class KutuphaneContext : DbContext
{
    public KutuphaneContext(DbContextOptions<KutuphaneContext> options) : base(options) {}

    public DbSet<Kitap> Kitaplar { get; set; }
    public DbSet<Uye> Uyeler { get; set; }
}

// -----------------------------
// KITAP CONTROLLER (Ekle/Sil/Güncelle)
// -----------------------------
using Microsoft.AspNetCore.Mvc;

public class KitapController : Controller
{
    private readonly KutuphaneContext _db;

    public KitapController(KutuphaneContext db)
    {
        _db = db;
    }

    // Liste
    public IActionResult Index()
    {
        return View(_db.Kitaplar.ToList());
    }

    // Ekle GET
    public IActionResult Ekle() => View();

    // Ekle POST
    [HttpPost]
    public IActionResult Ekle(Kitap k)
    {
        if (ModelState.IsValid)
        {
            _db.Kitaplar.Add(k);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(k);
    }

    // Güncelle GET
    public IActionResult Guncelle(int id)
    {
        var kitap = _db.Kitaplar.Find(id);
        return View(kitap);
    }

    // Güncelle POST
    [HttpPost]
    public IActionResult Guncelle(Kitap k)
    {
        _db.Kitaplar.Update(k);
        _db.SaveChanges();
        return RedirectToAction("Index");
    }

    // Sil
    public IActionResult Sil(int id)
    {
        var k = _db.Kitaplar.Find(id);
        _db.Kitaplar.Remove(k);
        _db.SaveChanges();
        return RedirectToAction("Index");
    }
}

// -----------------------------
// ÜYE CONTROLLER (Ekle / Sil / Güncelle / Engelle)
// -----------------------------
public class UyeController : Controller
{
    private readonly KutuphaneContext _db;

    public UyeController(KutuphaneContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        return View(_db.Uyeler.ToList());
    }

    public IActionResult Ekle() => View();

    [HttpPost]
    public IActionResult Ekle(Uye u)
    {
        _db.Uyeler.Add(u);
        _db.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Guncelle(int id)
    {
        return View(_db.Uyeler.Find(id));
    }

    [HttpPost]
    public IActionResult Guncelle(Uye u)
    {
        _db.Uyeler.Update(u);
        _db.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Sil(int id)
    {
        var u = _db.Uyeler.Find(id);
        _db.Uyeler.Remove(u);
        _db.SaveChanges();
        return RedirectToAction("Index");
    }

    // Üye Engelle / Pasif Yap
    public IActionResult Engelle(int id)
    {
        var u = _db.Uyeler.Find(id);
        u.AktifMi = false;
        _db.SaveChanges();
        return RedirectToAction("Index");
    }

    // Üye Aktif Et
    public IActionResult AktifEt(int id)
    {
        var u = _db.Uyeler.Find(id);
        u.AktifMi = true;
        _db.SaveChanges();
        return RedirectToAction("Index");
    }
}

// -----------------------------
// BASİT VIEW ÖRNEĞİ (Kitap Ekle)
// -----------------------------
@model Kitap

<h2>Kitap Ekle</h2>
<form asp-action="Ekle" method="post">
    <label>Kitap Adı:</label>
    <input asp-for="Ad" class="form-control" />

    <label>Yazar:</label>
    <input asp-for="Yazar" class="form-control" />
    <br />
    <button class="btn btn-primary">Kaydet</button>
</form>
