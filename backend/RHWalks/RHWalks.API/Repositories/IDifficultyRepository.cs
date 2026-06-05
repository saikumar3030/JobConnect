using JobConnect.API.Models.Domain;

namespace JobConnect.API.Repositories
{
    public interface IJobCategoryRepository
    {
        Task<IEnumerable<JobCategory>> GetAllAsync();
    }
}
