using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

using SatellitesOverheadBackend.Models;
using SatellitesOverheadBackend.Services;

namespace SatellitesOverheadBackend.Controllers;

[ApiController]
[Route("[controller]")]
public class SatellitesOverheadController(SatelliteDataServices satelliteDataServices) : ControllerBase
{
    [HttpGet("CalculateFractionOfStarlinkSatellites")]
    public async Task<IResult> CalculateFractionOfStarlinkSatellites()
    {
        var queryResult = await satelliteDataServices.CalculateFractionOfStarlinkSatellites();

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
        var queryResult = await satelliteDataServices.CountSatellitesInEachOrbitType();
        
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
        var queryResult = await satelliteDataServices.GetNMostRecentlyLaunchedSatellites(n);
        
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