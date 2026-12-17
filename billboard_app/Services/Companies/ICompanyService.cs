using billboard_app.Data.Entities;
using billboard_app.Services.Companies.Models;

namespace billboard_app.Services.Companies;

public interface ICompanyService
{
    Task<List<Company>> GetAllAsync();

    Task<Company?> GetByIdAsync(Guid id);

    Task<Guid> CreateAsync(CreateCompanyRequest request);
}