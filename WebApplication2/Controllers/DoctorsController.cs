using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // INDEX
        public IActionResult Index()
        {
            var doctors = _context.Doctors
                .Include(x => x.Hospital)
                .ToList();

            return View(doctors);
        }
        // GET CREATE
        public IActionResult Create()
        {
            ViewBag.Hospitals = _context.Hospitals.ToList();

            return View();
        }
        // POST CREATE
        [HttpPost]
        public IActionResult Create(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                _context.Doctors.Add(doctor);

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Hospitals = _context.Hospitals.ToList();

            return View(doctor);
        }
        
        // DETAILS
        public IActionResult Details(int id)
        {
            var doctor = _context.Doctors
                .Include(x => x.Hospital)
                .Include(x => x.PatientDoctors)
                .ThenInclude(x => x.Patient)
                .FirstOrDefault(x => x.Id == id);

            return View(doctor);
        }
        // GET EDIT
        public IActionResult Edit(int id)
        {
            var doctor = _context.Doctors
                .FirstOrDefault(x => x.Id == id);

            ViewBag.Hospitals = _context.Hospitals.ToList();

            return View(doctor);
        }
        // POST EDIT
        [HttpPost]
        public IActionResult Edit(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                _context.Doctors.Update(doctor);

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Hospitals = _context.Hospitals.ToList();

            return View(doctor);
        }
        // GET DELETE
        public IActionResult Delete(int id)
        {
            var doctor = _context.Doctors
                .Include(x => x.Hospital)
                .FirstOrDefault(x => x.Id == id);

            return View(doctor);
        }
        // POST DELETE
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var doctor = _context.Doctors
                .FirstOrDefault(x => x.Id == id);

            _context.Doctors.Remove(doctor);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        // GET ADD PATIENT
        public IActionResult AddPatient(int id)
        {
            var model = new AddPatientToDoctorViewModel
            {
                DoctorId = id,

                Doctor = _context.Doctors
                    .FirstOrDefault(x => x.Id == id),

                Patients = _context.Patients.ToList()
            };

            return View(model);
        }
        // POST ADD PATIENT
        [HttpPost]
        public IActionResult AddPatient(AddPatientToDoctorViewModel model)
        {
            var patientDoctor = new PatientDoctor
            {
                DoctorId = model.DoctorId,
                PatientId = model.PatientId
            };

            _context.PatientDoctors.Add(patientDoctor);

            _context.SaveChanges();

            return RedirectToAction("Details",
                new { id = model.DoctorId });
        }
    }
}