using JobConnect.API.Models.Domain;

namespace JobConnect.API.Repositories
{
    public interface IDifficultyRepository
    {
        Task<IEnumerable<Difficulty>> GetAllAsync();
    }
}
