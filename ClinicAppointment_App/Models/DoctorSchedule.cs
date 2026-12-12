namespace ClinicAppointment_App.Models
{
    public class DoctorSchedule
    {
        public int Schedule_Id { get; set; }
        public int Doc_Id { get; set; }
        public int DayOfWeek { get; set; }        // 0 = Sunday ... 6 = Saturday
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int SlotMinutes { get; set; }
    }
}
