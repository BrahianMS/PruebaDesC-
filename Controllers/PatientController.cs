using HospSanV.Data;
using HospSanV.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospSanV.Controllers;

public class PatientController : Controller
{
    private readonly PostgresDbContext _context;

    public PatientController(PostgresDbContext context)
    {
        _context = context;
    }
    
    public IActionResult Index()
    {
        var patients = _context.Patients.ToList();
        return View(patients);
    }

    [HttpPost]
    public IActionResult Create([Bind("Names,LastNames,Document,Age,Phone,Email,Status")] Patient patient)
    {
        bool patientExist = _context.Patients.Any(p => p.Document == patient.Document);
        bool emailExist = _context.Patients.Any(p => p.Email == patient.Email);
        if (!ModelState.IsValid)
        {
            TempData["error"] = "Error al crear el paciente. Por favor, revisa los datos.";
            return RedirectToAction(nameof(Index));
        }

        if (patientExist)
        {
            TempData["error"] = $"Error al crear el paciente. El documento ingresado ya se encuentra registrado";
            return RedirectToAction(nameof(Index));
        }
        if (emailExist)
        {
            TempData["error"] = $"Error al crear el paciente. El correo ingresado ya se encuentra registrado";
            return RedirectToAction(nameof(Index));
        }
        
        
        _context.Patients.Add(patient);
        _context.SaveChanges();
        TempData["message"] = "Paciente creado exitosamente";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var patient = _context.Patients.Find(id);
        return View(patient);
    }
    [HttpPost]
    public IActionResult Edit(int id, [Bind("Names,LastNames,Document,Age,Phone,Email,Status")] Patient updatePatient)
    {
        var passenger = _context.Patients.Find(id);
        if (passenger == null)
        {
            return NotFound();
        }
        passenger.Names = updatePatient.Names;
        passenger.LastNames = updatePatient.LastNames;
        passenger.Document = updatePatient.Document;
        passenger.Age = updatePatient.Age;
        passenger.Phone = updatePatient.Phone;
        passenger.Email = updatePatient.Email;
        passenger.Status = updatePatient.Status;
        _context.Patients.Update(passenger);
        _context.SaveChanges();
        TempData["message"] = "Paciente editado exitosamente!";
        return RedirectToAction(nameof(Index));
        
    }
    
    public IActionResult Destroy(int id)
    {
        var patient = _context.Patients.Find(id);
        if (patient == null)
        {
            return NotFound();
        }

        if (patient.Status == "Activo")
        {
            patient.Status = "Inactivo";
            TempData["message"] = "Paciente inactivado!";
        }
        else if (patient.Status == "Inactivo")
        {
            patient.Status = "Activo";
            TempData["message"] = "Paciente activado!";
        }


        _context.Patients.Update(patient);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));

    }
    public IActionResult Details(int id)
    {
        var patient = _context.Patients
            .Include(p => p.Appointments)
            .ThenInclude(a => a.Doctor)
            .FirstOrDefault(p => p.Id == id);


        if (patient == null)
            return NotFound();

        return View(patient);
    }
    
}