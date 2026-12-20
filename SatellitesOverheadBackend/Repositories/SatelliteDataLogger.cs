using SatellitesOverheadBackend.Models;

namespace SatellitesOverheadBackend.Repositories;

public class SatelliteDataLogger : ISatelliteDataLogger
{
    public async Task<ExceptionResponse<string>> ReadFromFileAsync(string filename)
    {
        var outputResponse = new ExceptionResponse<string> 
        {
            Content = "",
            IsSuccessful = true,
        };

        try
        {
            string result;
            using var streamReader = new StreamReader(filename);
            result = await streamReader.ReadToEndAsync();

            outputResponse.Content = result;
            return outputResponse;
        }
        catch(Exception exception)
        {
            outputResponse.IsSuccessful = false;
            outputResponse.Exception = exception;
            return outputResponse;
        }
    }

    public async Task<ExceptionResponse<Empty>> WriteToFileAsync(string filename, string contents)
    {
        var outputResponse = new ExceptionResponse<Empty> 
        {
            Content = new Empty(),
            IsSuccessful = true,
        };

        try
        {
            using var streamWriter = new StreamWriter(filename);
            await streamWriter.WriteAsync(contents);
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