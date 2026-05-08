using Domain.Models;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/companies")]
public class CompanyController(ICompanyService companyService) : ControllerBase
{
    [HttpGet]
    public async Task<List<Company>> GetListAsync()
    {
        return await companyService.GetCompaniesAsync();
    }

    [HttpPost]
    public async Task<bool> AddCompanyAsync(Company company)
    {
        return await companyService.AddCompanyAsync(company);
    }

    [HttpPut]
    public async Task<bool> UpdateCompanyAsync(Company company)
    {
        return await companyService.UpdateCompanyAsync(company);
    }

    [HttpDelete ("{id:int}")]
    public async Task<bool> DeleteCompanyAsync(int id)
    {
        return await companyService.DeleteCompanyAsync(id);
    }

    [HttpGet ("{id:int}")]
    public async Task<Company?> GetCompanyByIdAsync(int id)
    {
        return await companyService.GetCompanyByIdAsync(id);
    }
}