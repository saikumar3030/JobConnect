namespace JobConnect.API.Models.DTO
{
    public class JobDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double LengthInKm { get; set; }
        public string? JobImageUrl { get; set; }

        public CompanyDto Company { get; set; }
        public JobCategoryDto JobCategory { get; set; }
    }
}
