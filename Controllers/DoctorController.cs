using HospSanV.Data;
using HospSanV.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospSanV.Controllers;

public class DoctorController : Controller
{
    private readonly PostgresDbContext _context;
    
    public DoctorController(PostgresDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(string speciality)
    {
        var doctors = _context.Doctors.AsQueryable();
    
        if (!string.IsNullOrEmpty(speciality))
        {
            doctors = doctors.Where(d => d.Speciality == speciality);
        }
    
        var doctorsList = doctors.ToList();
    
        ViewBag.SelectedSpeciality = speciality;
    
        return View(doctorsList);
    }

    [HttpPost]
    public IActionResult Create([Bind("Names,LastNames,Document,Speciality,Phone,Email,Status")] Doctor doctor)
    {
        bool doctorExist = _context.Doctors.Any(d => d.Document == doctor.Document);
        bool emailExist = _context.Patients.Any(d => d.Email == doctor.Email);
        if (!ModelState.IsValid)
        {
            TempData["error"] = "Error al crear el doctor. Por favor, revisa los datos.";
            return RedirectToAction(nameof(Index));
        }

        if (doctorExist)
        {
            TempData["error"] = "Error al crear el doctor. El documento ingresado ya se encuentra registrado";
            return RedirectToAction(nameof(Index));
        }
        if (emailExist)
        {
            TempData["error"] = "Error al crear el doctor. El correo ingresado ya se encuentra registrado";
            return RedirectToAction(nameof(Index));
        }
        
        _context.Doctors.Add(doctor);
        _context.SaveChanges();
        TempData["success"] = "El doctor ha sido registrado";
        return RedirectToAction(nameof(Index));
    }
    
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var doctor = _context.Doctors.Find(id);
        return View(doctor);
    }
    [HttpPost]
    public IActionResult Edit(int id, [Bind("Names,LastNames,Document,Speciality,Phone,Email,Status")] Doctor updateDoctor)
    {
        var doctor = _context.Doctors.Find(id);
        if (doctor == null)
        {
            return NotFound();
        }
        doctor.Names = updateDoctor.Names;
        doctor.LastNames = updateDoctor.LastNames;
        doctor.Document = updateDoctor.Document;
        doctor.Speciality = updateDoctor.Speciality;
        doctor.Phone = updateDoctor.Phone;
        doctor.Email = updateDoctor.Email;
        doctor.Status = updateDoctor.Status;
        _context.Doctors.Update(doctor);
        _context.SaveChanges();
        TempData["message"] = "Doctor editado exitosamente!";
        return RedirectToAction(nameof(Index));
    }
    
    public IActionResult Destroy(int id)
    {
        var doctor = _context.Doctors.Find(id);
        if (doctor == null)
        {
            return NotFound();
        }

        if (doctor.Status == "Activo")
        {
            doctor.Status = "Inactivo";
            TempData["message"] = "Doctor inactivado!";
        }
        else if (doctor.Status == "Inactivo")
        {
            doctor.Status = "Activo";
            TempData["message"] = "Doctor activado!";
        }
        
        _context.Doctors.Update(doctor);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));

    }
    public IActionResult Details(int id)
    {
        var doctor = _context.Doctors
            .Include(d => d.Appointments)
            .FirstOrDefault(d => d.Id == id);


        if (doctor == null)
            return NotFound();

        return View(doctor);
    }
}