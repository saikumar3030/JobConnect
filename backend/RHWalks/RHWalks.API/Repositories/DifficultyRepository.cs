using Microsoft.EntityFrameworkCore;
using JobConnect.API.Data;
using JobConnect.API.Models.Domain;

namespace JobConnect.API.Repositories
{
    public class DifficultyRepository : IDifficultyRepository
    {
        private readonly JobConnectDbContext dbContext;

        public DifficultyRepository(JobConnectDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Difficulty>> GetAllAsync()
        {
            return await dbContext.Difficulties.ToListAsync();
        }
    }
}
