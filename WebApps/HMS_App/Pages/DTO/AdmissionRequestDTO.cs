using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Charts;


namespace HMS_App.Pages.DTO
{
    public class AdmissionRequestDTO
    {
        public int ID { get; set; }
        public string? Name { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime? ExpectedAdmissionDate { get; set; }
        public int? ProbableStay { get; set; }
        public string BookingType { get; set; }
        public string BookingSource { get; set; }
        public string Ward { get; set; }
        public string DoctorId { get; set; }
        public string FirstBedCategory { get; set; }
        public string SecondBedCategory { get; set; }
        public string BookingStatus { get; set; }
        public decimal? BookingAmount { get; set; }
        public string ReasonForAdmission { get; set; }
        public string Remarks { get; set; }
        public string InternalRemarks { get; set; }
    }
    public class Search // Search Criteria
    {
        private string SelectedFacility = "ALL";
        private string SearchCriteria = "IPNo";
        private string SearchValue = "";
        private DateTime? StartDate = DateTime.Today.AddDays(-30);
        private DateTime? EndDate = DateTime.Today;
    }

    public class Registration  // Registration Fields
    {
        private string PatientName = "";
        private string Company = "";
        private string PrivilegeCard = "";
        private DateTime? DateOfBirth = null;
        private string PassportNo = "";
        private string Address = "";
        private string Phone = "";
        private string IdentityNo = "";
        private string EmpNo = "";
        private string MobileNo = "";
        private string OldRegNo = "";
        private string Execunter = "";
    }

    public class Patient     // Patient Model Class
    {
        public string UHID { get; set; }
        public string PatientName { get; set; }
        public string Gender { get; set; }
        public string Age { get; set; }
        public string BedNo { get; set; }
        public string ExecunterStatus { get; set; }
        public string Company { get; set; }
        public string MobileNo { get; set; }
        public DateTime? DOB { get; set; }
        public string Address { get; set; }
        public string OldRegNo { get; set; }
        public string FatherName { get; set; }
    }

}
