using WorkstationMesAssignment.Web.Models;

namespace WorkstationMesAssignment.Web.Services;

public interface IPackageService
{
    Task<IReadOnlyList<string>> GetWorkstationNamesAsync();
    Task<IReadOnlyList<PackageCardDto>> GetPackagesAsync(string workstationName);
}

