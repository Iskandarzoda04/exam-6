using Dapper;
using Domain;
using Infrastructure.Data;
using Microsoft.Extensions.Logging;
using Infrastructure.Dtos.Company;
using Infrastructure.Interface;
namespace Infrastructure.Service;

public class CompanyService : ICompanyServices
{
    private readonly DataContext _context;
    private readonly ILogger<CompanyService> _logger;

    public CompanyService(DataContext context, ILogger<CompanyService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<int> CreateAsync(CreateCompanyDto companyDto)
    {
        try
        {
            _logger.LogInformation("Creating company {Name}", companyDto.Name);

            if (companyDto == null)
            {
               _logger.LogWarning("Company data is null");
            }
                
            if (string.IsNullOrWhiteSpace(companyDto.Name))

            {
                _logger.LogWarning("Company name is required");
            }
                

            if (string.IsNullOrWhiteSpace(companyDto.Phone))

            {
                _logger.LogWarning("Company phone is required");
            }
   

            if (string.IsNullOrWhiteSpace(companyDto.Email))
            {
                _logger.LogWarning("Company email is required");
            }
              

            using var conn = _context.GetConnection();

            var sql = @"
                insert into  companies(name, phone, email, created_at)
                values (@Name, @Phone, @Email, @CreatedAt);
            ";

            var cmp = await conn.ExecuteScalarAsync<int>(sql, companyDto);

            _logger.LogInformation("Company created successfully id={Id}", cmp);

            return cmp;
        }
        catch (Exception ex)
        {

            _logger.LogError(ex, "Error creating company");
            throw;
        }
    }


    public async Task<List<Company>> GetAllAsync()
    {
        try
        {
         _logger.LogInformation("Getting all companies");

            using var conn = _context.GetConnection();



             var sql ="select * from companies";

            var cmp =(await conn.QueryAsync<Company>(sql)).ToList();

            return cmp;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting companies");
            throw;
        }
    }

   
    public async Task<Company?> GetByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Getting company id={Id}", id);

            if (id <= 0)
            {
                _logger.LogWarning("Invalid company id={Id}", id);
            }

           

            using var conn = _context.GetConnection();


             var sql ="select * from companies WHERE id=@id";

            var cmp =await conn.QueryFirstOrDefaultAsync<Company>(sql, new { id });

            return cmp;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting company id={Id}", id);
            throw;
        }
    }

    
    public async Task<int> UpdateAsync(int id,UpdateCompanyDto companyDto)
    {
        try
        {
            _logger.LogInformation("Updating company id={Id}", id);

         
            if (companyDto == null)
            {
              _logger.LogWarning("Company data is null");
            }
                
            if (string.IsNullOrWhiteSpace(companyDto.Name))

            {
                _logger.LogWarning("Company name is required");
            }
                

            if (string.IsNullOrWhiteSpace(companyDto.Phone))

            {
                _logger.LogWarning("Company phone is required");
            }
   

            if (string.IsNullOrWhiteSpace(companyDto.Email))
            {
                _logger.LogWarning("Company email is required");
            }
              


            using var conn = _context.GetConnection();

            var sql = @"update companies
                       set name=@Name,
                       phone=@Phone,
                       email=@Email
                       where id=@id;";

            var cmp = await conn.ExecuteAsync(sql, new { id, companyDto.Name, companyDto.Phone, companyDto.Email });

            if (cmp == 0)
            {
                _logger.LogWarning("Company not found id={Id}", id);
            }
               

            _logger.LogInformation("Company updated id={Id}", id);

            return cmp;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating company id={Id}", id);
            throw;
        }
    }

   
    public async Task<int> DeleteAsync(int id)
    {
        try
        {
            _logger.LogWarning("Deleting company id={Id}", id);

            if (id <= 0)
            {
                _logger.LogWarning("Invalid company id={Id}", id);
            }
               

            using var conn = _context.GetConnection();

            var sql = "delete from companies where id=@id";

            var cmp = await conn.ExecuteAsync(sql, new { id });

            if (cmp == 0)
            {
                _logger.LogWarning("Company not found id={Id}", id);
            }
              
            _logger.LogInformation("Company deleted id={Id}", id);

            return cmp;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting company id={Id}", id);
            throw;
        }
    }

}

