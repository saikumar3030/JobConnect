using Microsoft.EntityFrameworkCore;
using JobConnect.API.Data;
using JobConnect.API.Models.Domain;

namespace JobConnect.API.Repositories
{
    public class JobCategoryRepository : IJobCategoryRepository
    {
        private readonly JobConnectDbContext dbContext;

        public JobCategoryRepository(JobConnectDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<JobCategory>> GetAllAsync()
        {
            return await dbContext.Difficulties.ToListAsync();
        }
    }
}
