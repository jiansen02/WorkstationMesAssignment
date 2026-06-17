namespace WorkstationMesAssignment.Web.Models;

public class Package
{
    public int Id { get; set; }
    public required string PackageIcn { get; set; }
    public required string ProductionRunId { get; set; }
    public int CurrentLayer { get; set; }
    public int TotalLayers { get; set; }
    public required string QueueCode { get; set; }
    public required string LayerCode { get; set; }
    public int Quantity { get; set; }
    public required string Status { get; set; }
    public int WorkstationId { get; set; }
    public Workstation? Workstation { get; set; }
}

