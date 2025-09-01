namespace HMS_App.Pages.DTO
{
    public class PatientDetailsDTO
    {
        public string? Facility { get; set; }
        public int RegId { get; set; }
        public string? UHID { get; set; }
        public string? PatientName { get; set; }
        public DateTime? DOB { get; set; }
        public string? Age_Gender { get; set; }
        public string? Company { get; set; }
        public string? Mobile { get; set; }
        public string? Address { get; set; }
        public string? GuardianName { get; set; }
        public string? EMPNo { get; set; }
        public string? OldRegNo { get; set; }
    }

    public class CompanyDTO
    {
        public int CompanyId { get; set; }
        public string? CompanyName { get; set; }
        
    }
}
