using SatellitesOverheadBackend.Models;

namespace SatellitesOverheadBackend.Repositories;

public interface ISatelliteDataLogger
{
    public Task<ExceptionResponse<StreamReader>> ReadFromFileAsync(string filename);
    public Task<ExceptionResponse<Empty>> WriteToFileAsync(string filename, string content);
}