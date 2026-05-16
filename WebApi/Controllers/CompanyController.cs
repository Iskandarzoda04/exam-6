using Microsoft.AspNetCore.Mvc;
using Infrastructure.Interface;
using Infrastructure.Dtos.Company;
using Domain;

namespace WebApi.Controllers;

[ApiController]
[Route("api/companies")]
public class CompanyController 
{
    private readonly ICompanyServices _service;

    public CompanyController(ICompanyServices service)
    {
        _service = service;
    }

  
    [HttpGet]
    public async Task<List<Company>> GetAll()
    {
        return await _service.GetAllAsync();
    }

   
    [HttpGet("{id}")]
    public async Task<Company?> GetById(int id)
    {
        return await _service.GetByIdAsync(id);
    }

    [HttpPost]
    public async Task<int> Create(CreateCompanyDto createCompanyDto)
    {
        return await _service.CreateAsync(createCompanyDto);
    }

    
    [HttpPut("{id}")]
    public async Task<int> Update(int id, UpdateCompanyDto updateCompanyDto)
    {
        return await _service.UpdateAsync(id, updateCompanyDto);
    }

    
    [HttpDelete("{id}")]
    public async Task<int> Delete(int id)
    {
        return await _service.DeleteAsync(id);
    }
}