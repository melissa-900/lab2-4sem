using Lab2.Models;
using Lab2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Lab2.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly IDoctorService _service;
        private readonly IHospitalService _hospitalService;

        public DoctorsController(IDoctorService service, IHospitalService hospitalService)
        {
            _service = service;
            _hospitalService = hospitalService;
        }

        public async Task<IActionResult> Index() => View(await _service.GetAllAsync());

        public async Task<IActionResult> Upsert(int? id)
        {
            var hospitals = await _hospitalService.GetAllAsync();
            ViewBag.Hospitals = new SelectList(hospitals, "Id", "Name");
            return id == null ? View(new Doctor()) : View(await _service.GetByIdAsync(id.Value) ?? new Doctor());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Doctor doctor)
        {
            var allDoctors = await _service.GetAllAsync();
            if (allDoctors.Any(d => d.FullName.Trim().Equals(doctor.FullName?.Trim(), StringComparison.OrdinalIgnoreCase) && d.Id != doctor.Id))
            {
                ModelState.AddModelError("FullName", "Лікар з таким ПІБ вже працює в системі.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Hospitals = new SelectList(await _hospitalService.GetAllAsync(), "Id", "Name", doctor.HospitalId);
                return View(doctor);
            }
            await _service.SaveAsync(doctor);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost] public async Task<IActionResult> Delete(int id) { await _service.DeleteAsync(id); return RedirectToAction(nameof(Index)); }
    }
}