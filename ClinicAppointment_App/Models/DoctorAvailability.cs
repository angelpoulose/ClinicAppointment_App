namespace ClinicAppointment_App.Models
{
    public class DoctorAvailability
    {
        public int? Doc_Id { get; set; }
        public List<DoctorSchedule>? Schedules { get; set; }
        public List<TimeOff>? TimeOffs { get; set; }
    }
}
