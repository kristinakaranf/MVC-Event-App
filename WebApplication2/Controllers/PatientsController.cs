using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class PatientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PatientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // INDEX
        public IActionResult Index()
        {
            var patients = _context.Patients.ToList();

            return View(patients);
        }

        // GET CREATE
        public IActionResult Create()
        {
            return View();
        }

        // POST CREATE
        [HttpPost]
        public IActionResult Create(Patient patient)
        {
            if (ModelState.IsValid)
            {
                _context.Patients.Add(patient);

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(patient);
        }

        // DETAILS
        public IActionResult Details(int id)
        {
            var patient = _context.Patients
                .FirstOrDefault(x => x.Id == id);

            return View(patient);
        }
        // GET EDIT
        public IActionResult Edit(int id)
        {
            var patient = _context.Patients
                .FirstOrDefault(x => x.Id == id);

            return View(patient);
        }
        // POST EDIT
        [HttpPost]
        public IActionResult Edit(Patient patient)
        {
            if (ModelState.IsValid)
            {
                _context.Patients.Update(patient);

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(patient);
        }
        // GET DELETE
        public IActionResult Delete(int id)
        {
            var patient = _context.Patients
                .FirstOrDefault(x => x.Id == id);

            return View(patient);
        }
        // POST DELETE
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var patient = _context.Patients
                .FirstOrDefault(x => x.Id == id);

            _context.Patients.Remove(patient);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}