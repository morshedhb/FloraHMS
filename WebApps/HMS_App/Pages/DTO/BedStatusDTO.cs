using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace HMS_App.Pages.DTO
{
	public class BedStatusDTO
    {
        public int BedCategoryId { get; set; }
        public string? BedCategoryName { get; set; }

        public int RegistrationId { get; set; }
        public string RegistrationNo { get; set; }
        public string? EncounterNo { get; set; }
        public string? PatientName { get; set; }
        public string? AgeGender { get; set; }
        public string? Ward_Bed { get; set; }
    }

    public class BedStatusDTO1
    {
        public string? BedStatusId1 { get; set; }
        public string? BedStatusName1 { get; set; }
    }

    public class BedStatusDTO2
    {
        

        public string RegistrationNo { get; set; }
        public string? EncounterNo { get; set; }
        public string? PatientName { get; set; }
        public string? AgeGender { get; set; }
        public string? Ward_Bed { get; set; }
    }

}
