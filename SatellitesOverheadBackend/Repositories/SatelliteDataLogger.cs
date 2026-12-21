using SatellitesOverheadBackend.Models;

namespace SatellitesOverheadBackend.Repositories;

public class SatelliteDataLogger : ISatelliteDataLogger
{
    public async Task<ExceptionResponse<StreamReader>> ReadFromFileAsync(string filename)
    {
        var outputResponse = new ExceptionResponse<StreamReader> 
        {
            IsSuccessful = true,
        };

        try
        {
            outputResponse.Content = new StreamReader(filename);
            return outputResponse;
        }
        catch(Exception exception)
        {
            outputResponse.IsSuccessful = false;
            outputResponse.Exception = exception;
            return outputResponse;
        }
    }

    public async Task<ExceptionResponse<Empty>> WriteToFileAsync(string filename, string content)
    {
        var outputResponse = new ExceptionResponse<Empty> 
        {
            IsSuccessful = true,
        };

        try
        {
            using var streamWriter = new StreamWriter(filename);
            await streamWriter.WriteAsync(content);

            return outputResponse;
        }   
        catch(Exception exception)
        {
            outputResponse.IsSuccessful = false;
            outputResponse.Exception = exception;
            return outputResponse;
        }
    }
}