using Microsoft.EntityFrameworkCore;
using JobConnect.API.Models.Domain;

namespace JobConnect.API.Data
{
    public class JobConnectDbContext: DbContext
    {
        public JobConnectDbContext(DbContextOptions<JobConnectDbContext> dbContextOptions) : base(dbContextOptions)
        {

        }

        public DbSet<JobCategory> Difficulties { get; set; }
        public DbSet<Company> Companys { get; set; }
        public DbSet<Job> Jobs { get; set; }

        public DbSet<Image> images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data for Difficulties
            // Easy, Medium, Hard
            var difficulties = new List<JobCategory>()
            {
                new JobCategory()
                {
                    Id = Guid.Parse("54466f17-02af-48e7-8ed3-5a4a8bfacf6f"),
                    Name = "Easy"
                },
                new JobCategory()
                {
                    Id = Guid.Parse("ea294873-7a8c-4c0f-bfa7-a2eb492cbf8c"),
                    Name = "Medium"
                },
                new JobCategory()
                {
                    Id = Guid.Parse("f808ddcd-b5e5-4d80-b732-1ca523e48434"),
                    Name = "Hard"
                }
            };

            // Seed difficulties to the database
            modelBuilder.Entity<JobCategory>().HasData(difficulties);


            // Seed data for Companys
            var Companys = new List<Company>
            {
                new Company
                {
                    Id = Guid.Parse("f7248fc3-2585-4efb-8d1d-1c555f4087f6"),
                    Name = "Riyadh",
                    code = "ASP",
                    CompanyImageUrl = "https://images.pexels.com/photos/5169056/pexels-photo-5169056.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=1"
                },
                new Company
                {
                    Id = Guid.Parse("6884f7d7-ad1f-4101-8df3-7a6fa7387d81"),
                    Name = "Dammam",
                    code = "Dam",
                    CompanyImageUrl = null
                },
                new Company
                {
                    Id = Guid.Parse("14ceba71-4b51-4777-9b17-46602cf66153"),
                    Name = "Jeddah",
                    code = "Jed",
                    CompanyImageUrl = null
                },
                new Company
                {
                    Id = Guid.Parse("cfa06ed2-bf65-4b65-93ed-c9d286ddb0de"),
                    Name = "London",
                    code = "UK",
                    CompanyImageUrl = "https://images.pexels.com/photos/4350631/pexels-photo-4350631.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=1"
                },
                new Company
                {
                    Id = Guid.Parse("906cb139-415a-4bbb-a174-1a1faf9fb1f6"),
                    Name = "Makkah",
                    code = "Mak",
                    CompanyImageUrl = "https://images.pexels.com/photos/13918194/pexels-photo-13918194.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=1"
                },
                new Company
                {
                    Id = Guid.Parse("f077a22e-4248-4bf6-b564-c7cf4e250263"),
                    Name = "Asir",
                    code = "SOT",
                    CompanyImageUrl = null
                },
            };

            modelBuilder.Entity<Company>().HasData(Companys);

        }


    }
}
