namespace VehicleManagement.Applications.DTOs
{
    public class VehicleCreateDto
    {
        public string VehicleName { get; set; }

        public string Model { get; set; }

        public string RegistrationNumber { get; set; }

        public string Color { get; set; }

        public string InsuranceCompany { get; set; }

        public string PolicyNumber { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
}
