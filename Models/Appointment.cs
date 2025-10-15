namespace HospSanV.Models;

public class Appointment
{
    public int Id { get; set; }
    public DateTimeOffset DateHour { get; set; }
    public string Status {get; set;}
    
    public int PatientId  { get; set; }
    public Patient? Patient { get; set; }
    
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    
    public ICollection<Mail> Mails { get; set; } = new List<Mail>();
}