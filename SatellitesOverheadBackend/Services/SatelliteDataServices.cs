using SatellitesOverheadBackend.Models;
using SatellitesOverheadBackend.Repositories;

namespace SatellitesOverheadBackend.Services;

public class SatelliteDataServices(SatelliteDataManager satelliteDataManager)
{
    public async Task<ExceptionResponse<SatelliteOrbitTypeCounts>> CountSatellitesInEachOrbitType()
    {
        var outputResponse = new ExceptionResponse<SatelliteOrbitTypeCounts>
        {
            IsSuccessful = true
        };
        
        var getResponse = await satelliteDataManager.GetSatellitesAsync();

        if (!getResponse.IsSuccessful)
        {
            outputResponse.IsSuccessful = false;
            outputResponse.Exception = getResponse.Exception;
            return outputResponse;
        }

        var satelliteData = getResponse.Content;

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

        outputResponse.Content = satelliteOrbitTypeCounts;
        return outputResponse;
    }

    public async Task<ExceptionResponse<float>> CalculateFractionOfStarlinkSatellites()
    {
        var outputResponse = new ExceptionResponse<float>
        {
            IsSuccessful = true
        };
        
        var getResponse = await satelliteDataManager.GetSatellitesAsync();

        if (!getResponse.IsSuccessful)
        {
            outputResponse.IsSuccessful = false;
            outputResponse.Exception = getResponse.Exception;
            return outputResponse;
        }

        var satelliteData = getResponse.Content;

        float starlinkCount = satelliteData
            .Where(satelliteData => satelliteData.IsStarlink)
            .Count();
        
        outputResponse.Content = starlinkCount / satelliteData.Count;
        return outputResponse;
    }

    public async Task<ExceptionResponse<IEnumerable<SatelliteData>>> GetNMostRecentlyLaunchedSatellites(int n)
    {
        var outputResponse = new ExceptionResponse<IEnumerable<SatelliteData>>
        {
            IsSuccessful = true
        };
        
        var getResponse = await satelliteDataManager.GetSatellitesAsync();

        if (!getResponse.IsSuccessful)
        {
            outputResponse.IsSuccessful = false;
            outputResponse.Exception = getResponse.Exception;
            return outputResponse;
        }

        var satelliteData = getResponse.Content;

        var mostRecentSatellites = satelliteData
            .OrderByDescending(satelliteData => satelliteData.Designator.launchYear)
            .ThenByDescending(satelliteData => satelliteData.Designator.launchNumber)
            .ThenByDescending(satelliteData => satelliteData.Designator.piceOfLaunch.Length)
            .ThenByDescending(satelliteData => satelliteData.Designator.piceOfLaunch)
            .Take(n);

        outputResponse.Content = mostRecentSatellites;
        return outputResponse;
    }
}