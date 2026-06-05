using Microsoft.EntityFrameworkCore;
using JobConnect.API.Data;
using JobConnect.API.Models.Domain;
using System.Globalization;

namespace JobConnect.API.Repositories
{
    public class SQLJobRepository : IJobRepository
    {
        private readonly JobConnectDbContext dbContext;

        public SQLJobRepository(JobConnectDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<Job> CreateJobAsync(Job Job)
        {
            await dbContext.Jobs.AddAsync(Job);
            await dbContext.SaveChangesAsync();
            return Job;
        }

        public async Task<Job?> DeleteJobAsync(Guid id)
        {
            var existingJob = await dbContext.Jobs.FirstOrDefaultAsync(x => x.Id == id);

            if (existingJob == null)
            {
                return null;
            }

            dbContext.Jobs.Remove(existingJob);
            await dbContext.SaveChangesAsync();

            return existingJob;
        }

        public async Task<List<Job>> GetAllJobAsync(string? filterOn = null, string? filterQuery = null,
        string? sortBy  = null, bool? isAscending = true , int pageNumber = 1, int pageSize = 10)

        {
          
            var Jobs = dbContext.Jobs.Include("JobCategory").Include("Company").AsQueryable();

            // For Filtering 
            if(string.IsNullOrWhiteSpace(filterOn) == false && string.IsNullOrWhiteSpace(filterQuery) == false)
            {
                if (filterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
                    Jobs = Jobs.Where(x => x.Name.Contains(filterQuery));
            }

            // For Sorting
            if(string.IsNullOrWhiteSpace(sortBy) == false)
            {
                if (sortBy.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    Jobs = Jobs.OrderBy(x => x.Name);
                }
            }

            // For pagination
            var skipResults = (pageNumber - 1) * pageSize;

            return await Jobs.Skip(skipResults).Take(pageSize).ToListAsync();


            //return await dbContext.Jobs
            //    .Include("JobCategory")
            //    .Include("Company").ToListAsync();


        }

        public async Task<Job?> GetJobByIdAsync(Guid id)
        {
            return await dbContext.Jobs
                .Include("JobCategory")
                .Include("Company")
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Job?> UpdateJobAsync(Guid id, Job Job)
        {
            var existingJob = await dbContext.Jobs.FirstOrDefaultAsync(x => x.Id == id);

            if (existingJob == null)
            {
                return null;
            }
                
            existingJob.Name = Job.Name;
            existingJob.Description = Job.Description;
            existingJob.LengthInKm = Job.LengthInKm;
            existingJob.JobImageUrl = Job.JobImageUrl;
            existingJob.JobCategoryId = Job.JobCategoryId;
            existingJob.CompanyId = Job.CompanyId;

            await dbContext.SaveChangesAsync();

            return existingJob;
        }
    }
}
