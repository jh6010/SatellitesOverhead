namespace SatellitesOverheadBackend.Models;

public record SatelliteData
{
    public required string Name {get; set;}
    public required double MeanMotion {get; set;}
    public required bool IsStarlink {get; set;}
    public required InternationalDesignator Designator {get; set;}
}