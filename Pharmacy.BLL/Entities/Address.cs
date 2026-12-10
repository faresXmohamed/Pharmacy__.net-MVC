namespace Pharmacy.BLL.Entities
{
    public class Address
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Area { get; set; } = string.Empty;

        public string Street { get; set; } = string.Empty;

        public string Building { get; set; } = string.Empty;

        public string? ApartmentNumber { get; set; }

        public decimal Latitude { get; set; }

        public decimal Longitude { get; set; }

        public bool IsDefault { get; set; }

        public ApplicationUser User { get; set; }

        public ICollection<Order> Orders { get; set; }
            = new List<Order>();
    }
}