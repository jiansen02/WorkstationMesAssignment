using Microsoft.EntityFrameworkCore;
using WorkstationMesAssignment.Web.Data;
using WorkstationMesAssignment.Web.Models;

namespace WorkstationMesAssignment.Web.Services;

public class PackageService : IPackageService
{
    private readonly AppDbContext _dbContext;

    public PackageService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<string>> GetWorkstationNamesAsync()
    {
        return await _dbContext.Workstations
            .OrderBy(workstation => workstation.Name)
            .Select(workstation => workstation.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PackageCardDto>> GetPackagesAsync(string workstationName)
    {
        return await _dbContext.Packages
            .AsNoTracking()
            .Where(package => package.Workstation != null && package.Workstation.Name == workstationName)
            .OrderBy(package => package.Id)
            .Select(package => new PackageCardDto(
                package.PackageIcn,
                package.ProductionRunId,
                package.CurrentLayer,
                package.TotalLayers,
                package.QueueCode,
                package.LayerCode,
                package.Quantity,
                package.Status))
            .ToListAsync();
    }
}

