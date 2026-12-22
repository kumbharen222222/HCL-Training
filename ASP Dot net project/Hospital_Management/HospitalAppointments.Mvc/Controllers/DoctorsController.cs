using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalAppointments.Mvc.Data;
using HospitalAppointments.Mvc.Models;
using HospitalAppointments.Mvc.ViewModels;

namespace HospitalAppointments.Mvc.Controllers;

public class DoctorsController : Controller
{
    private readonly AppDbContext _db;
    public DoctorsController(AppDbContext db) { _db = db; }

    // GET /Doctors
    public async Task<IActionResult> Index()
    {
        var doctors = await _db.Doctors.OrderBy(d => d.Name).ToListAsync();
        return View(doctors);
    }

    // GET /Doctors/Create
    [HttpGet]
    public IActionResult Create() => View("Form", new DoctorFormViewModel());

    // POST /Doctors/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DoctorFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);

        var doctor = new Doctor
        {
            Name = model.Name.Trim(),
            Specialization = model.Specialization.Trim(),
            Fee = model.Fee
        };

        _db.Doctors.Add(doctor);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"{doctor.Name} was added.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Doctors/Edit/3
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var doctor = await _db.Doctors.FindAsync(id);
        if (doctor is null) return NotFound();

        return View("Form", new DoctorFormViewModel
        {
            Id = doctor.Id,
            Name = doctor.Name,
            Specialization = doctor.Specialization,
            Fee = doctor.Fee
        });
    }

    // POST /Doctors/Edit/3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DoctorFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View("Form", model);

        var doctor = await _db.Doctors.FindAsync(id);
        if (doctor is null) return NotFound();

        doctor.Name = model.Name.Trim();
        doctor.Specialization = model.Specialization.Trim();
        doctor.Fee = model.Fee;

        await _db.SaveChangesAsync();

        TempData["Success"] = $"{doctor.Name} was updated.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Doctors/Delete/3
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var doctor = await _db.Doctors.FindAsync(id);
        if (doctor is null) return NotFound();

        ViewBag.AppointmentCount = await _db.Appointments.CountAsync(a => a.DoctorId == id);
        return View(doctor);
    }

    // POST /Doctors/Delete/3
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var doctor = await _db.Doctors.FindAsync(id);
        if (doctor is null) return NotFound();

        // Safe delete: refuse if the doctor still has appointments.
        var hasAppointments = await _db.Appointments.AnyAsync(a => a.DoctorId == id);
        if (hasAppointments)
        {
            TempData["Error"] = $"{doctor.Name} has appointments and can't be deleted.";
            return RedirectToAction(nameof(Index));
        }

        _db.Doctors.Remove(doctor);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"{doctor.Name} was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
