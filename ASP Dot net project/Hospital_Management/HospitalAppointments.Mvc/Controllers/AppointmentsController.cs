using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // SelectListItem
using Microsoft.EntityFrameworkCore;
using HospitalAppointments.Mvc.Data;
using HospitalAppointments.Mvc.Models;
using HospitalAppointments.Mvc.ViewModels;

namespace HospitalAppointments.Mvc.Controllers;

public class AppointmentsController : Controller
{
    private readonly AppDbContext _db;
    public AppointmentsController(AppDbContext db) { _db = db; }

    // The clinic's fixed time slots: every 30 minutes, 09:00 to 16:30.
    private static readonly string[] Slots =
    [
        "09:00", "09:30", "10:00", "10:30", "11:00", "11:30", "12:00", "12:30",
        "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30"
    ];

    // ------------------------------------------------------------
    // GET /Appointments or /Appointments?status=Booked
    // ------------------------------------------------------------
    public async Task<IActionResult> Index(AppointmentStatus? status)
    {
        IQueryable<Appointment> query = _db.Appointments
            .Include(a => a.Doctor)
            .Include(a => a.Patient);

        if (status.HasValue)
            query = query.Where(a => a.Status == status.Value);

        var list = await query.OrderByDescending(a => a.AppointmentTime).ToListAsync();

        ViewBag.ActiveStatus = status;
        return View(list);
    }

    // ------------------------------------------------------------
    // GET /Appointments/Details/4
    // ------------------------------------------------------------
    public async Task<IActionResult> Details(int id)
    {
        var appointment = await _db.Appointments
            .Include(a => a.Doctor)
            .Include(a => a.Patient)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment is null) return NotFound();

        ViewBag.NextSteps = NextSteps(appointment.Status);
        return View(appointment);
    }

    // ------------------------------------------------------------
    // GET /Appointments/Book
    // ------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Book()
    {
        var model = new BookAppointmentViewModel();
        await FillDropdownsAsync(model);
        return View(model);
    }

    // ------------------------------------------------------------
    // POST /Appointments/Book
    // ------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(BookAppointmentViewModel model)
    {
        // 1. DataAnnotation checks (required fields, lengths)
        if (!ModelState.IsValid)
        {
            await FillDropdownsAsync(model);
            return View(model);
        }

        // 2. Fixed time slot check (guards against forged POST values)
        if (string.IsNullOrEmpty(model.Time) || !Slots.Contains(model.Time))
        {
            ModelState.AddModelError(nameof(model.Time), "Please choose a valid time slot.");
            await FillDropdownsAsync(model);
            return View(model);
        }

        var time = TimeSpan.Parse(model.Time);
        var appointmentTime = model.Date!.Value.Date + time;

        // 3. Future-only check
        if (appointmentTime <= DateTime.Now)
        {
            ModelState.AddModelError(nameof(model.Date), "The appointment must be in the future.");
            await FillDropdownsAsync(model);
            return View(model);
        }

        // 4. Verify doctor and patient exist in the database
        var doctor = await _db.Doctors.FindAsync(model.DoctorId);
        var patient = await _db.Patients.FindAsync(model.PatientId);
        if (doctor is null || patient is null)
        {
            ModelState.AddModelError(string.Empty, "Please choose a valid doctor and patient.");
            await FillDropdownsAsync(model);
            return View(model);
        }

        // 5. No double booking check (done last, after all cheaper/input checks)
        var slotTaken = await _db.Appointments.AnyAsync(a =>
            a.DoctorId == doctor.Id &&
            a.AppointmentTime == appointmentTime &&
            a.Status != AppointmentStatus.Cancelled);

        if (slotTaken)
        {
            ModelState.AddModelError(string.Empty, $"{doctor.Name} is already booked at that time.");
            await FillDropdownsAsync(model);
            return View(model);
        }

        // 6. Create appointment with Fee snapshot from doctor.Fee
        var appointment = new Appointment
        {
            DoctorId = doctor.Id,
            PatientId = patient.Id,
            AppointmentTime = appointmentTime,
            Reason = model.Reason.Trim(),
            Fee = doctor.Fee,
            Status = AppointmentStatus.Booked,
            CreatedAt = DateTime.UtcNow
        };

        // 7. Save with DbUpdateException guard for concurrent double-booking race conditions
        try
        {
            _db.Appointments.Add(appointment);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, $"{doctor.Name} is already booked at that time.");
            await FillDropdownsAsync(model);
            return View(model);
        }

        TempData["Success"] = $"Appointment #{appointment.Id} booked with {doctor.Name}.";
        return RedirectToAction(nameof(Details), new { id = appointment.Id });
    }

    // ------------------------------------------------------------
    // POST /Appointments/UpdateStatus/4
    // ------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, AppointmentStatus newStatus, string? returnUrl = null)
    {
        var appointment = await _db.Appointments.FindAsync(id);
        if (appointment is null) return NotFound();

        var allowed = NextSteps(appointment.Status);
        if (!allowed.Contains(newStatus))
        {
            TempData["Error"] = $"Cannot change status from {appointment.Status} to {newStatus}.";
            return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction(nameof(Details), new { id });
        }

        appointment.Status = newStatus;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Appointment #{id} marked as {newStatus}.";
        return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction(nameof(Details), new { id });
    }

    private async Task FillDropdownsAsync(BookAppointmentViewModel model)
    {
        model.Doctors = await _db.Doctors
            .OrderBy(d => d.Name)
            .Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = $"{d.Name} ({d.Specialization} · ₹{d.Fee:N0})"
            })
            .ToListAsync();

        model.Patients = await _db.Patients
            .OrderBy(p => p.Name)
            .Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.Name} ({p.Phone})"
            })
            .ToListAsync();

        model.TimeSlots = Slots
            .Select(s => new SelectListItem { Value = s, Text = s })
            .ToList();
    }

    private static List<AppointmentStatus> NextSteps(AppointmentStatus current) => current switch
    {
        AppointmentStatus.Booked => [AppointmentStatus.Confirmed, AppointmentStatus.Cancelled],
        AppointmentStatus.Confirmed => [AppointmentStatus.Completed, AppointmentStatus.Cancelled],
        _ => []
    };
}
