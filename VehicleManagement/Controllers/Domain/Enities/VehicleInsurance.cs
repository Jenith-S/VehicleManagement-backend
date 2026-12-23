namespace VehicleManagement.Controllers.Domain.Enities
{
    public class VehicleInsurance
    {
        public int Id { get; set; }

        public string InsuranceCompany { get; set; }

        public string PolicyNumber { get; set; }

       //public int token {get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        // Foreign Key
        public int VehicleId { get; set; }

        // Navigation Property
        public Vehicle Vehicle { get; set; }
    }
}
