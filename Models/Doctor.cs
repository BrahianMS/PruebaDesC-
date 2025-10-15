namespace HospSanV.Models;

public class Doctor
{
    public int Id { get; set; }
    public string Names { get; set; }
    public string LastNames { get; set; }
    public string Document { get; set; }
    public string Speciality { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Status { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    
    public string FullName => $"{Names} {LastNames}";
}