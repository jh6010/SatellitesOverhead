using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SatellitesOverheadBackend.Models;
using SatellitesOverheadBackend.Services;

namespace SatellitesOverheadBackend.Controllers;

[ApiController]
[Route("[controller]")]
public class SatellitesOverheadController: ControllerBase
{
    [HttpGet("CalculateFractionOfStarlinkSatellites")]
    public async Task<IResult> CalculateFractionOfStarlinkSatellites()
    {
        float queryResult = await SatelliteDataServices.CalculateFractionOfStarlinkSatellites();
        return Results.Ok(queryResult);
    }

    [HttpGet("CountSatellitesInEachOrbitType")]
    public async Task<IResult> CountSatellitesInEachOrbitType()
    {
        SatelliteOrbitTypeCounts queryResult = await SatelliteDataServices.CountSatellitesInEachOrbitType();
        return Results.Ok(queryResult);
    }

    [HttpGet("GetNMostRecentlyLaunchedSatellites")]
    public async Task<IResult> GetNMostRecentlyLaunchedSatellites(int n)
    {
        IEnumerable<SatelliteData> queryResult = await SatelliteDataServices.GetNMostRecentlyLaunchedSatellites(n);
        return Results.Ok(queryResult);
    }
}