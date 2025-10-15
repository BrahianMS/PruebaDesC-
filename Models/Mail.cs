namespace HospSanV.Models;

public class Mail
{
    public int Id { get; set; }
    public string Subject { get; set; }
    public string Body { get; set; }
    public string Status { get; set; }
    
    public int AppointmentId { get; set; }
    public Appointment Appointment { get; set; }
}