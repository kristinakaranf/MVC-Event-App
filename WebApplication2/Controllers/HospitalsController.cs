using Microsoft.AspNetCore.Mvc;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class HospitalsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HospitalsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // INDEX
        public IActionResult Index()
        {
            var hospitals = _context.Hospitals.ToList();

            return View(hospitals);
        }
        // GET CREATE
        public IActionResult Create()
        {
            return View();
        }

// POST CREATE
        [HttpPost]
        public IActionResult Create(Hospital hospital)
        {
            if (ModelState.IsValid)
            {
                _context.Hospitals.Add(hospital);

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(hospital);
        }
        // DETAILS
        public IActionResult Details(int id)
        {
            var hospital = _context.Hospitals
                .FirstOrDefault(x => x.Id == id);

            return View(hospital);
        }
        // GET EDIT
        public IActionResult Edit(int id)
        {
            var hospital = _context.Hospitals
                .FirstOrDefault(x => x.Id == id);

            return View(hospital);
        }
        // POST EDIT
        [HttpPost]
        public IActionResult Edit(Hospital hospital)
        {
            if (ModelState.IsValid)
            {
                _context.Hospitals.Update(hospital);

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(hospital);
        }
        // GET DELETE
        public IActionResult Delete(int id)
        {
            var hospital = _context.Hospitals
                .FirstOrDefault(x => x.Id == id);

            return View(hospital);
        }
        // POST DELETE
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var hospital = _context.Hospitals
                .FirstOrDefault(x => x.Id == id);

            _context.Hospitals.Remove(hospital);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}