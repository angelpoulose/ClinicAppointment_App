using System.ComponentModel.DataAnnotations;

namespace ClinicAppointment_App.Models
{
    public class checkboxlisthelper
    {
        public string? Value { get; set; }
        public string? Text { get; set; }
        public bool IsChecked { get; set; }
    }
    public class Doctor
    {
        public string[]? selectedqual { get; set; }
        public List<checkboxlisthelper>? qualList { get; set; }
        public int Doc_Id { get; set; }

        public int Dept_Id { get; set; }

        public string? Doc_FullName { get; set; }

        public int? Doc_age { get; set; }

        public string? Doc_Phone { get; set; }

        public string? Doc_photo { get; set; }

        public string? Doc_email { get; set; }

        public string? Doc_Qualification { get; set; }

        public string? Doc_Address { get; set; }

        public string? Doc_Gender { get; set; }

        public int? ExperienceYears { get; set; }

        public string? Doc_status { get; set; }

        public int reg_id { get; set; }
        public string? una { get; set; }
        public string? pw { get; set; }
        [Compare("pw", ErrorMessage = "Passwords do not match")]
        public string? confirm_pw { get; set; }
        public string? log_type { get; set; }
    }
}
