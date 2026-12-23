namespace VehicleManagement.Controllers.Domain.Enities
{
    public class Vehicle
    {
        public int Id { get; set; }

        public string VehicleName { get; set; }

        public string Model { get; set; }

        public string RegistrationNumber { get; set; }

        public string Color { get; set; }

        // Navigation Property
        public VehicleInsurance Insurance { get; set; }
    }
}
