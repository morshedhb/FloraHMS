namespace HMS_App.Pages.DTO.Appointment
{
    public class SpecializationDTO
    {
        public int ID { get; set; }
        public string? Name { get; set; }
    }

    public class AllDoctorDTO
    {
        public int ID { get; set; }
        public string? Name { get; set; }
    }
    public class TimeSlotDTO
    {
        public string DocId { get; set; }
        public string? Time { get; set; }
        public bool? Flag { get; set; }
        public string? AppSubject { get; set; }
        public string? AppToolTio { get; set; }
    }
    public class AppointListDTO
    {
        public string? FromTime { get; set; }
        public string? AppSubject { get; set; }
        public string? AppToolTio { get; set; }
    }

    public class VisiteType
    {
        public int ID { get; set; }
        public string? Name { get; set; }
    }
    public class AppStatusType
    {
        public int ID { get; set; }
        public string? Name { get; set; }
    }
    public class AppType
    {
        public int ID { get; set; }
        public string? Name { get; set; }
    }

    public class AppCaseType
    {
        public int ID { get; set; }
        public string? Name { get; set; }
    }
    public class AppReferralType
    {
        public int ID { get; set; }
        public string? Name { get; set; }
    }
    public class AppProvider
    {
        public int ID { get; set; }
        public string? Name { get; set; }
    }

    public class AppointmentStatus
    {
        public int ID { get; set; }
        public string? Status { get; set; }
        public int? AppCount { get; set; }
        public int? CancelCount { get; set; }
    }



}
