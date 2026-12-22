using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalAppointments.Mvc.Data;
using HospitalAppointments.Mvc.Models;
using HospitalAppointments.Mvc.ViewModels;

namespace HospitalAppointments.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) { _db = db; }

    public async Task<IActionResult> Index()
    {
        var doctorCount = await _db.Doctors.CountAsync();
        var patientCount = await _db.Patients.CountAsync();

        // "today" as a RANGE: from today 00:00 up to (not including) tomorrow 00:00.
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var todayCount = await _db.Appointments.CountAsync(a =>
            a.AppointmentTime >= today &&
            a.AppointmentTime < tomorrow &&
            a.Status != AppointmentStatus.Cancelled);

        // Money is only "collected" after the visit is Completed.
        var feesCollected = await _db.Appointments
            .Where(a => a.Status == AppointmentStatus.Completed)
            .SumAsync(a => a.Fee);

        // Bring each appointment WITH its doctor and its patient (SQL JOINs),
        // so the page can print their names.
        var recent = await _db.Appointments
            .Include(a => a.Doctor)
            .Include(a => a.Patient)
            .OrderByDescending(a => a.Id)
            .Take(5)
            .ToListAsync();

        var model = new DashboardViewModel(doctorCount, patientCount, todayCount, feesCollected, recent);
        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View(new ErrorViewModel(requestId));
    }
}
