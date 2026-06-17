namespace WorkstationMesAssignment.Web.Models;

public class Workstation
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<Package> Packages { get; set; } = new();
}

