using Domain;
using Infrastructure.Dtos.Company;
namespace Infrastructure.Interface;
using Domain;
public interface ICompanyServices
{
    Task<List<Company>> GetAllAsync();
    Task<Company?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateCompanyDto companyDto);
    Task<int> UpdateAsync(int id, UpdateCompanyDto companyDto);
    Task<int> DeleteAsync(int id);
}
