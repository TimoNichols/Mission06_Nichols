using Microsoft.AspNetCore.Mvc;
using Mission06_Nichols.Models;

namespace Mission06_Nichols.Controllers
{
    public class HomeController : Controller
    {
        private MovieContext _context;

        public HomeController(MovieContext context)
        {
            _context = context;
        }

        // Home page
        public IActionResult Index()
        {
            return View();
        }

        // Get to Know Joel page
        public IActionResult GetToKnowJoel()
        {
            return View();
        }

        // Movie form - GET (show the blank form)
        [HttpGet]
        public IActionResult AddMovie()
        {
            return View();
        }

        // Movie form - POST (receive the submitted form, save to DB)
        [HttpPost]
        public IActionResult AddMovie(Movie response)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(response);
                _context.SaveChanges();
                return View("Confirmation", response);
            }
            else
            {
                return View(response);
            }
        }

        public IActionResult MovieCollection()
        {
            var movies = _context.Movies.ToList();

            return View(movies);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movieToEdit = _context.Movies
                .Single(x => x.MovieId == id);

            return View("AddMovie", movieToEdit);
        }

        [HttpPost]
        public IActionResult Edit(Movie updatedInfo)
        {
            _context.Movies.Update(updatedInfo);
            _context.SaveChanges();

            return RedirectToAction("MovieCollection");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var movieToDelete = _context.Movies
                .Single(x => x.MovieId == id);

            return View(movieToDelete);
        }

        [HttpPost]

        public IActionResult Delete(Movie movie)
        {
            _context.Movies.Remove(movie);
            _context.SaveChanges();

            return RedirectToAction("MovieCollection");
        }
    }
}