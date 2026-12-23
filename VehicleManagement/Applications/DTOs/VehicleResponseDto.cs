namespace VehicleManagement.Applications.DTOs
{
    public class VehicleResponseDto
    {
        public int Id { get; set; }

        public string VehicleName { get; set; }

        public string Model { get; set; }

        public string RegistrationNumber { get; set; }

        public string Color { get; set; }

        public int InsuranceId { get; set; }

        public string InsuranceCompany { get; set; }

        public string PolicyNumber { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
}
