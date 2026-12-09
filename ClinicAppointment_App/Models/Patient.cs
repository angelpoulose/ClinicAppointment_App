using System.ComponentModel.DataAnnotations;

namespace ClinicAppointment_App.Models
{
    public class Patient
    {
        public int Patient_Id { get; set; }

        public string? Patient_FullName { get; set; }
        public int Patient_age { get; set; }

        public string? Patient_Email { get; set; }

        public string? Patient_Phone { get; set; }

        public DateTime? Patient_DOB { get; set; }

        public string? Patient_Gender { get; set; }

        public string? Patient_Address { get; set; }
        public string? Patient_status { get; set; }
        public string? una { get; set; }
        public string? pw { get; set; }
        [Compare("pw", ErrorMessage = "Passwords do not match")]
        public string? confirm_pw { get; set; }
        public string? log_type { get; set; }
    }
}
