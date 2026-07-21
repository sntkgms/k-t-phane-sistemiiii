using Microsoft.AspNetCore.Mvc;
using kütüphane_sistemiiii.Models;
using System.Linq;

namespace kütüphane_sistemiiii.Controllers
{
    public class BookController : Controller
    {
        private readonly AppDbContext _context;

        public BookController(AppDbContext context)
        {
            _context = context;
        }

        // 📚 Kitapları listele + 🔍 Arama
        public IActionResult Index(string search)
        {
            var books = _context.Books.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                books = books.Where(x => x.Title.Contains(search));
            }

            return View(books.ToList());
        }

        // 📄 Kitap ekleme sayfası
        public IActionResult Create()
        {
            return View();
        }

        // 💾 Kitap kaydet
        [HttpPost]
        public IActionResult Create(Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Books.Add(book);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // ✏️ Güncelleme sayfası
        public IActionResult Edit(int id)
        {
            var book = _context.Books.Find(id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // 💾 Güncelleme işlemi
        [HttpPost]
        public IActionResult Edit(Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Books.Update(book);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // ❌ Silme
        public IActionResult Delete(int id)
        {
            var book = _context.Books.Find(id);

            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // 🔥 Test için hızlı ekleme
        public IActionResult AddTest()
        {
            var book = new Book
            {
                Title = "C# Öğreniyorum",
                Author = "Sena",
                Year = 2024
            };

            _context.Books.Add(book);
            _context.SaveChanges();

            return Content("Kitap eklendi!");
        }
    }
}