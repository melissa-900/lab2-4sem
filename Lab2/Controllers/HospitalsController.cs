using Lab2.Models;
using Lab2.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab2.Controllers
{
    public class HospitalsController : Controller
    {
        private readonly IHospitalService _service;
        public HospitalsController(IHospitalService service) => _service = service;

        public async Task<IActionResult> Index() => View(await _service.GetAllAsync());

        public async Task<IActionResult> Upsert(int? id) =>
            id == null ? View(new Hospital()) : View(await _service.GetByIdAsync(id.Value) ?? new Hospital());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upsert(Hospital hospital)
        {
            var allHospitals = await _service.GetAllAsync();
            if (allHospitals.Any(h => h.Name.Trim().Equals(hospital.Name?.Trim(), StringComparison.OrdinalIgnoreCase) && h.Id != hospital.Id))
            {
                ModelState.AddModelError("Name", "Медичний заклад з такою назвою вже зареєстрований у системі.");
            }

            if (!ModelState.IsValid) return View(hospital);
            await _service.SaveAsync(hospital);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost] public async Task<IActionResult> Delete(int id) { await _service.DeleteAsync(id); return RedirectToAction(nameof(Index)); }
    }
}