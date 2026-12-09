using System.ComponentModel.DataAnnotations;

namespace ClinicAppointment_App.Models
{
    public class loginCls
    {
        [Required(ErrorMessage ="enter a username")]
        public string? una { get; set; }
        [Required(ErrorMessage = "enter a password")]
        public string? pw { get; set; }
    }
}
