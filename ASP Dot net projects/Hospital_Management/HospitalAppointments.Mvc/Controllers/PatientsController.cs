using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalAppointments.Mvc.Data;
using HospitalAppointments.Mvc.Models;
using HospitalAppointments.Mvc.ViewModels;

namespace HospitalAppointments.Mvc.Controllers;

public class PatientsController : Controller
{
    private readonly AppDbContext _db;
    public PatientsController(AppDbContext db) { _db = db; }

    // GET /Patients
    public async Task<IActionResult> Index()
    {
        var patients = await _db.Patients.OrderBy(p => p.Name).ToListAsync();
        return View(patients);
    }

    // GET /Patients/Create
    [HttpGet]
    public IActionResult Create() => View("Form", new PatientFormViewModel());

    // POST /Patients/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PatientFormViewModel model)
    {
        if (!ModelState.IsValid) return View("Form", model);

        var patient = new Patient
        {
            Name = model.Name.Trim(),
            Phone = model.Phone.Trim(),
            Age = model.Age
        };

        _db.Patients.Add(patient);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"{patient.Name} was added.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Patients/Edit/3
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var patient = await _db.Patients.FindAsync(id);
        if (patient is null) return NotFound();

        return View("Form", new PatientFormViewModel
        {
            Id = patient.Id,
            Name = patient.Name,
            Phone = patient.Phone,
            Age = patient.Age
        });
    }

    // POST /Patients/Edit/3
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PatientFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View("Form", model);

        var patient = await _db.Patients.FindAsync(id);
        if (patient is null) return NotFound();

        patient.Name = model.Name.Trim();
        patient.Phone = model.Phone.Trim();
        patient.Age = model.Age;

        await _db.SaveChangesAsync();

        TempData["Success"] = $"{patient.Name} was updated.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Patients/Delete/3
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var patient = await _db.Patients.FindAsync(id);
        if (patient is null) return NotFound();

        ViewBag.AppointmentCount = await _db.Appointments.CountAsync(a => a.PatientId == id);
        return View(patient);
    }

    // POST /Patients/Delete/3
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var patient = await _db.Patients.FindAsync(id);
        if (patient is null) return NotFound();

        // Safe delete: refuse if the patient still has appointments.
        var hasAppointments = await _db.Appointments.AnyAsync(a => a.PatientId == id);
        if (hasAppointments)
        {
            TempData["Error"] = $"{patient.Name} has appointments and can't be deleted.";
            return RedirectToAction(nameof(Index));
        }

        _db.Patients.Remove(patient);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"{patient.Name} was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
