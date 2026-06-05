namespace JobConnect.API.Models.DTO
{
    public class AddJobRequestDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public double LengthInKm { get; set; }
        public string? JobImageUrl { get; set; }

        public Guid JobCategoryId { get; set; }

        public Guid CompanyId { get; set; }
    }
}
