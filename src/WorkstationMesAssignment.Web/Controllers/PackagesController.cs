using Microsoft.AspNetCore.Mvc;
using WorkstationMesAssignment.Web.Services;

namespace WorkstationMesAssignment.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PackagesController : ControllerBase
{
    private readonly IPackageService _packageService;

    public PackagesController(IPackageService packageService)
    {
        _packageService = packageService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPackages([FromQuery] string workstation = "MES 10")
    {
        var packages = await _packageService.GetPackagesAsync(workstation);
        return Ok(packages);
    }
}

