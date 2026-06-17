using Microsoft.EntityFrameworkCore;
using WorkstationMesAssignment.Web.Models;

namespace WorkstationMesAssignment.Web.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext)
    {
        await dbContext.Database.EnsureCreatedAsync();

        if (await dbContext.Workstations.AnyAsync())
        {
            return;
        }

        var mes10 = new Workstation { Name = "MES 10" };
        var mes11 = new Workstation { Name = "MES 11" };

        mes10.Packages.AddRange(new[]
        {
            Package("0506841", "C16724", 6, 6, "QP247", "K", 54, "CLOSED"),
            Package("0506842", "C16724", 3, 6, "QP247", "K", 18, "OPEN"),
            Package("0506843", "C16724", 5, 6, "QP247", "L", 36, "OPEN"),
            Package("0506844", "C16724", 6, 6, "QP247", "M", 45, "OPEN"),
            Package("0506802", "C16725", 6, 6, "QP245", "L", 60, "CLOSED"),
            Package("0506803", "C16725", 6, 6, "QP245", "K", 60, "CLOSED"),
            Package("0506322", "C16724", 6, 6, "QP245", "K", 50, "OPEN"),
            Package("0506323", "C16724", 6, 6, "QP245", "K", 50, "OPEN"),
            Package("0506324", "C16724", 6, 6, "QP245", "K", 50, "OPEN")
        });

        mes11.Packages.AddRange(new[]
        {
            Package("1107001", "C18011", 2, 6, "QP311", "A", 12, "OPEN"),
            Package("1107002", "C18011", 4, 6, "QP311", "B", 24, "OPEN"),
            Package("1107003", "C18012", 6, 6, "QP312", "C", 36, "CLOSED"),
            Package("1107004", "C18012", 1, 6, "QP312", "A", 8, "OPEN"),
            Package("1107005", "C18013", 6, 6, "QP313", "D", 42, "CLOSED"),
            Package("1107006", "C18013", 5, 6, "QP313", "E", 48, "OPEN")
        });

        dbContext.Workstations.AddRange(mes10, mes11);
        await dbContext.SaveChangesAsync();
    }

    private static Package Package(
        string packageIcn,
        string productionRunId,
        int currentLayer,
        int totalLayers,
        string queueCode,
        string layerCode,
        int quantity,
        string status)
    {
        return new Package
        {
            PackageIcn = packageIcn,
            ProductionRunId = productionRunId,
            CurrentLayer = currentLayer,
            TotalLayers = totalLayers,
            QueueCode = queueCode,
            LayerCode = layerCode,
            Quantity = quantity,
            Status = status
        };
    }
}

