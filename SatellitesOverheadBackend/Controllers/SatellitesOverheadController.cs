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
        var queryResult = await SatelliteDataServices.CalculateFractionOfStarlinkSatellites();

        if (queryResult.IsSuccessful)
        {
            return Results.Ok(queryResult.Content);
        }
        else
        {
            return Results.InternalServerError();
        }
    }

    [HttpGet("CountSatellitesInEachOrbitType")]
    public async Task<IResult> CountSatellitesInEachOrbitType()
    {
        var queryResult = await SatelliteDataServices.CountSatellitesInEachOrbitType();
        
        if (queryResult.IsSuccessful)
        {
            return Results.Ok(queryResult.Content);
        }
        else
        {
            return Results.InternalServerError();
        }
    }

    [HttpGet("GetNMostRecentlyLaunchedSatellites")]
    public async Task<IResult> GetNMostRecentlyLaunchedSatellites(int n)
    {
        var queryResult = await SatelliteDataServices.GetNMostRecentlyLaunchedSatellites(n);
        
        if (queryResult.IsSuccessful)
        {
            return Results.Ok(queryResult.Content);
        }
        else
        {
            return Results.InternalServerError();
        }
    }
}