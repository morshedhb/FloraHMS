using System.ComponentModel.DataAnnotations;

namespace HMS_App.Pages.DTO.Appointment
{
    public class AppointmentFormModel
    {
        public string UHID { get; set; }

        [Required(ErrorMessage = "First Name is required")]
        public string FirstName { get; set; }

        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public DateTime? DOB { get; set; }
        public string Age { get; set; }
        public string AgeYear { get; set; }
        public string AgeMonth { get; set; }
        public string AgeDay { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Mobile is required")]
        [Phone(ErrorMessage = "Invalid mobile number")]
        public string Mobile { get; set; }

        public string? Email { get; set; }
        public string? Note { get; set; }
       // public bool Recurrence { get; set; }
        [Required(ErrorMessage = "Facility is required")]
        public string Facility { get; set; }

        [Required(ErrorMessage = "Visit Type is required")]
        public string VisitType { get; set; }

        [Required(ErrorMessage = "Type is required")]
        public string Type { get; set; }

        [Required(ErrorMessage = "Provider is required")]
        public string Provider { get; set; }

        public DateTime? ApptDate { get; set; }
        public string? ApptTimeFrom { get; set; }
        public string? ApptTimeTo { get; set; }

        public string Status { get; set; }

        [Required(ErrorMessage = "Appointment Type is required")]
        public string AppointmentType { get; set; }
        [Required(ErrorMessage = "Referral Type is required")]
        public string ReferralType { get; set; }
        public string CaseType { get; set; }


    }
}
