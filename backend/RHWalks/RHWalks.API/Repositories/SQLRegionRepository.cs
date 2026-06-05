using Microsoft.EntityFrameworkCore;
using JobConnect.API.Data;
using JobConnect.API.Models.Domain;

namespace JobConnect.API.Repositories
{
    public class SQLCompanyRepository : ICompanyRepository
    {
        private readonly JobConnectDbContext dbContext;

        public SQLCompanyRepository(JobConnectDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<List<Company>> GetAllAsync()
        {
           return await dbContext.Companys.ToListAsync();
        }

        public async Task<Company?> GetByIdAsync(Guid Id)
        {
            return await dbContext.Companys.FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task<Company> CreateAsync(Company Company)
        {
            await dbContext.Companys.AddAsync(Company);
            await dbContext.SaveChangesAsync();
            return Company;
        }

        public async Task<Company?> UpdateAsync(Guid id, Company Company)
        {
            var existingCompany = await dbContext.Companys.FirstOrDefaultAsync(x => x.Id == id);

            if (existingCompany == null)
            {
                return null;
            }

            existingCompany.code = Company.code;
            existingCompany.Name = Company.Name;
            existingCompany.CompanyImageUrl = Company.CompanyImageUrl;

            await dbContext.SaveChangesAsync();
            return existingCompany;
        }

        public async Task<Company?> DeleteAsync(Guid id)
        {
            var existingCompany = await dbContext.Companys.FirstOrDefaultAsync(x => x.Id == id);

            if (existingCompany == null)
            {
                return null;
            }

            dbContext.Companys.Remove(existingCompany);
            await dbContext.SaveChangesAsync();
            return existingCompany;
        }
    }
}
