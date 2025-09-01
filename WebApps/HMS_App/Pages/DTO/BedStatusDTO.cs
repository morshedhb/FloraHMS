using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace HMS_App.Pages.DTO
{
    public class BedCategoryDTO
    {
        public int BedCategoryId { get; set; }
        public string? BedCategoryName { get; set; }
    }

    public class BookDashboardAdmissionDTO
    {
        public string? BedCategoryName { get; set; }
        public string? BedNo { get; set; }
        public Dictionary<string, object> DynamicColumns { get; set; }

    }


    public class PreferredBedCategoryDTO
    {
        public int ServiceId { get; set; }
        public string? ServiceName { get; set; }
    }

    public class BedStatusDTO
    {
        public string? BedStatusCode { get; set; }
        public string? BedStatusName { get; set; }
        public string? BedStatusColor { get; set; }
    }

    public class BedStatusDTO2
    {

        public int RegistrationId { get; set; }
        public string? RegistrationNo { get; set; }
        public string? EncounterNo { get; set; }
        public string? PatientName { get; set; }
        public string? AgeGender { get; set; }
        public string? Ward_Bed { get; set; }
    }

    public class BedPatientInfo
    {
        public int BedId { get; set; }
        public string BedNo { get; set; } = string.Empty;
        public string? Remark { get; set; }
        public string BedCatg { get; set; } = string.Empty;
        public int WardNo { get; set; }
        public string BedCategoryName { get; set; } = string.Empty;
        public string WardName { get; set; } = string.Empty;
        public string BedStatus { get; set; } = string.Empty;
        public int RegistrationId { get; set; }
        public string RegistrationNo { get; set; } = string.Empty;
        public string EncounterNo { get; set; } = string.Empty;
        public string Patient_Name { get; set; } = string.Empty;
        public DateTime Admission_Date { get; set; }
        public string Doctor_Name { get; set; } = string.Empty;
        public string CompanyType { get; set; } = string.Empty;
        public string EncounterStatusColor { get; set; } = string.Empty;
        public int EncounterStatusID { get; set; }
        public bool IsMedicalAlert { get; set; }
        public bool IsMLC { get; set; }
        public string? BlockedRemark { get; set; }
        public bool Unchecked { get; set; }
    }


}
