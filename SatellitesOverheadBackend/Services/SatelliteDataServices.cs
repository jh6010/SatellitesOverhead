using SatellitesOverheadBackend.Models;
using SatellitesOverheadBackend.Repositories;

namespace SatellitesOverheadBackend.Services;

static class SatelliteDataServices
{
    public static async Task<SatelliteOrbitTypeCounts> CountSatellitesInEachOrbitType()
    {
        var satelliteData = await SatelliteDataManager.GetSatellitesAsync();

        var satelliteOrbitTypeCounts = new SatelliteOrbitTypeCounts {
            InLowEarthOrbit = satelliteData
                .Where(satelliteData => (1440 / satelliteData.MeanMotion) < 128)
                .Count(),
            InMediumEarthOrbit = satelliteData
                .Where(satelliteData => (1440 / satelliteData.MeanMotion) >= 128 && 1440 / satelliteData.MeanMotion < 1436)
                .Count(),
            InGeostationaryEarthOrbit = satelliteData
                .Where(satelliteData => 1440 / satelliteData.MeanMotion >=  1436)
                .Count()
        };

        return satelliteOrbitTypeCounts;
    }

    public static async Task<float> CalculateFractionOfStarlinkSatellites()
    {
        var satelliteData = await SatelliteDataManager.GetSatellitesAsync();

        float starlinkCount = satelliteData
            .Where(satelliteData => satelliteData.IsStarlink)
            .Count();
        
        return starlinkCount / satelliteData.Count;
    }
}