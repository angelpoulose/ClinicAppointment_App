namespace ClinicAppointment_App.Models
{
    public class TimeOff
    {
        public int TimeOff_Id { get; set; }
        public int Doc_Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? Reason { get; set; }
    }
}
