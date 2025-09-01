namespace HMS_App.Pages.DTO.Appointment
{
    public class AppListDataModel
    {
        public string AppointmentDate { get; set; }
        public string AppointmentTime { get; set; }
        public string AppointmentDay { get; set; }
        public string DoctorName { get; set; }
        public string LocationName { get; set; }
        public string Status { get; set; }
        public string BookedBy { get; set; }
        public string BookedDate { get; set; }
        public string? Notes { get; set; }
        public string? Recurrence { get; set; } 
    }
}
