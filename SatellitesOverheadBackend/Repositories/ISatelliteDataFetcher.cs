using SatellitesOverheadBackend.Models;

namespace SatellitesOverheadBackend.Repositories;

public interface ISatelliteDataFetcher
{
    public Task<ExceptionResponse<string>> FetchAsync();
}