namespace WorkstationMesAssignment.Web.Models;

public record PackageCardDto(
    string PackageIcn,
    string ProductionRunId,
    int CurrentLayer,
    int TotalLayers,
    string QueueCode,
    string LayerCode,
    int Quantity,
    string Status);

