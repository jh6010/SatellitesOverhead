namespace SatellitesOverheadBackend.Models;

public record SatelliteOrbitTypeCounts
{
    public required int InLowEarthOrbit {get; set;}
    public required int InMediumEarthOrbit {get; set;}
    public required int InGeostationaryEarthOrbit {get; set;}
}