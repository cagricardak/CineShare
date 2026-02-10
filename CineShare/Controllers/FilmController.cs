using Microsoft.AspNetCore.Mvc;
using CineShare.Models;

namespace CineShare.Controllers
{
    public class FilmController : Controller
    {
        // Geçici veri listesi (veritabanı yerine)
        private static List<Film> _filmler = new List<Film>();

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Film film)
        {
            if (ModelState.IsValid)
            {
                _filmler.Add(film);
                return RedirectToAction("List");
            }
            return View(film);
        }

        public IActionResult List()
        {
            return View(_filmler);
        }
    }
}
