using JobConnect.API.Models.Domain;

namespace JobConnect.API.Repositories
{
    public interface ICompanyRepository
    {
        Task<List<Company>>GetAllAsync();

        Task<Company?> GetByIdAsync(Guid Id);

        Task<Company> CreateAsync(Company Company);

        Task<Company?> UpdateAsync(Guid id, Company Company);

        Task<Company?> DeleteAsync(Guid id);

    }
}
