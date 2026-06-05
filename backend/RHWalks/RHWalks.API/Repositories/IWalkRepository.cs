using JobConnect.API.Models.Domain;

namespace JobConnect.API.Repositories
{
    public interface IJobRepository
    {
        Task<Job> CreateJobAsync(Job Job);
        Task<List<Job>> GetAllJobAsync(string? filterOn = null , string? filterQuery = null , string? 
        sortBy  = null , bool? isAscending = true , int pageNumber = 1 , int pageSize = 10);

        Task<Job?> GetJobByIdAsync(Guid id);

        Task<Job?> UpdateJobAsync(Guid id, Job Job);

        Task<Job?> DeleteJobAsync(Guid id);


    }
}
