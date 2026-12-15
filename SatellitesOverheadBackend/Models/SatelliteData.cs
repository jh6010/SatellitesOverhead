namespace SatellitesOverheadBackend.Models;

record SatelliteData
{
    public required string Name;
    public required double MeanMotion;
    public required bool IsStarlink;
}