using Microsoft.AspNetCore.Mvc.RazorPages;
using WorkstationMesAssignment.Web.Models;
using WorkstationMesAssignment.Web.Services;

namespace WorkstationMesAssignment.Web.Pages;

public class IndexModel : PageModel
{
    private readonly IPackageService _packageService;

    public IndexModel(IPackageService packageService)
    {
        _packageService = packageService;
    }

    public string SelectedWorkstation { get; private set; } = "MES 10";
    public IReadOnlyList<string> Workstations { get; private set; } = Array.Empty<string>();
    public IReadOnlyList<PackageCardDto> Packages { get; private set; } = Array.Empty<PackageCardDto>();

    public async Task OnGetAsync(string? workstation)
    {
        Workstations = await _packageService.GetWorkstationNamesAsync();
        SelectedWorkstation = string.IsNullOrWhiteSpace(workstation) ? "MES 10" : workstation;

        if (!Workstations.Contains(SelectedWorkstation))
        {
            SelectedWorkstation = Workstations.FirstOrDefault() ?? "MES 10";
        }

        Packages = await _packageService.GetPackagesAsync(SelectedWorkstation);
    }
}

