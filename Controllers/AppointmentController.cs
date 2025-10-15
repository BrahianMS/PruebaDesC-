using HospSanV.Data;
using HospSanV.Models;
using HospSanV.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospSanV.Controllers;

public class AppointmentController : Controller
{
    private readonly PostgresDbContext _context;
    private readonly EmailService _emailService;

    public AppointmentController(PostgresDbContext context, EmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    [HttpGet]
    public IActionResult Create()
    {
        var doctors = _context.Doctors
            .Where(d => d.Status == "Activo")
            .ToList();

        var patients = _context.Patients
            .Where(p => p.Status == "Activo")
            .ToList();

        ViewBag.Doctors = doctors;
        ViewBag.Patients = patients;

        return View();
    }

    [HttpPost]
    [HttpPost]
        public async Task<IActionResult> Create([Bind("DateHour,Status,DoctorId,PatientId")] Appointment appointment)
        {
            var doctor = await _context.Doctors
                .Include(d => d.Appointments)
                .FirstOrDefaultAsync(d => d.Id == appointment.DoctorId);
            
            var patientver = await _context.Patients
                .Include(p => p.Appointments)
                .FirstOrDefaultAsync(p => p.Id == appointment.PatientId);

            appointment.DateHour = appointment.DateHour.ToUniversalTime();

            // Validate doctors availability
            bool alreadyApp = doctor.Appointments.Any(a => a.DateHour == appointment.DateHour);
            if (doctor == null || alreadyApp)
            {
                TempData["message"] = "El doctor seleccionado no tiene disponibilidad a la hora seleccionada.";
                return RedirectToAction("Create");
            }

            // Validate that the patient does not have an active appointment with the same doctor
            bool alreadyAppointed = patientver.Appointments.Any(a => a.DateHour == appointment.DateHour);

            if (alreadyAppointed)
            {
                TempData["message"] = "Este paciente ya tiene una cita activa a la hora seleccionada.";
                return RedirectToAction("Create");
            }
            
            // Add appointment
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == appointment.PatientId);
            if (patient != null)
            {
                string subject = "Confirmación de Cita Médica";
                string body = $"Estimado {patient.FullName},\n\n" +
                              $"Se ha registrado una cita médica con el/la Dr/a. {doctor.FullName}.\n" +
                              $"Fecha y hora: {appointment.DateHour.ToLocalTime().ToString("yyyy-MM-dd HH:mm")}\n\n" +
                              "Por favor, asegúrese de estar disponible en ese momento.\n\n" +
                              "Saludos,\nEquipo de Hospital San Vicente";

                try
                {
                    // Send confirmation email
                    await _emailService.SendEmailAsync(patient.Email, subject, body);

                    // Register on database
                    var mailRecord = new Mail
                    {
                        Subject = subject,
                        Body = body,
                        Status = "Enviado",
                        AppointmentId = appointment.Id
                    };
                    _context.Mails.Add(mailRecord);
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    var mailRecord = new Mail
                    {
                        Subject = subject,
                        Body = body,
                        Status = "No enviado",
                        AppointmentId = appointment.Id
                    };
                    _context.Mails.Add(mailRecord);
                    await _context.SaveChangesAsync();

                    TempData["message"] = "Error al enviar el correo de confirmación: " + ex.Message;
                }
            }

            TempData["message"] = "Cita registrada exitosamente.";
            return RedirectToAction("Details", "Patient", new { id = appointment.PatientId });
        }

    public IActionResult Cancel(int id)
    {
        var appointment = _context.Appointments.Find(id);

        if (appointment == null)
            return NotFound();

        appointment.Status = "Cancelada";
        _context.SaveChanges();
        return RedirectToAction("Details", "Patient", new { id = appointment.PatientId });
    }
    public IActionResult Atend(int id)
    {
        var appointment = _context.Appointments.Find(id);

        if (appointment == null)
            return NotFound();

        appointment.Status = "Atendida";
        _context.SaveChanges();
        return RedirectToAction("Details", "Doctor", new { id = appointment.PatientId });
    }
    
}