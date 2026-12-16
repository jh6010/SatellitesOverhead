namespace SatellitesOverheadBackend.Models;

record SatelliteOrbitTypeCounts
{
    required public int InLowEarthOrbit;
    required public int InMediumEarthOrbit;
    required public int InGeostationaryEarthOrbit;
}